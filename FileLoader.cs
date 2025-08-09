using CSharp_DiffCompare.Services;
using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CSharp_DiffCompare.IO
{
    public static class FileLoader
    {
        /// <summary>
        /// Returns a local path: either the local file path or a downloaded temp file if URL provided.
        /// Supports transforming Google Docs/Sheets viewing links to export links.
        /// </summary>
        public static async Task<string> GetLocalPathAsync(string localPath, string url, IProgress<int>? progress, int baseProgress, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(url))
            {
                var exportUrl = GoogleUrlHelper.TryToExportUrl(url.Trim());

                using var http = new HttpClient();
                http.Timeout = TimeSpan.FromSeconds(60);

                var resp = await http.GetAsync(exportUrl, ct);
                resp.EnsureSuccessStatusCode();

                var fileName = ExtractFileNameFromUrl(exportUrl);
                if (string.IsNullOrWhiteSpace(Path.GetExtension(fileName)))
                    fileName += GuessExtensionFromContentType(resp.Content.Headers.ContentType?.MediaType);

                var outPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}_{fileName}");
                await using var fs = File.Create(outPath);
                await resp.Content.CopyToAsync(fs, ct);
                progress?.Report(baseProgress + 10);
                return outPath;
            }
            else if (!string.IsNullOrWhiteSpace(localPath))
            {
                if (!File.Exists(localPath)) throw new FileNotFoundException("File not found", localPath);
                progress?.Report(baseProgress + 10);
                return localPath;
            }

            throw new InvalidOperationException("Provide either a local file path or a URL.");
        }

        private static string ExtractFileNameFromUrl(string url)
        {
            try
            {
                var uri = new Uri(url);
                var fname = Path.GetFileName(uri.LocalPath);
                return string.IsNullOrWhiteSpace(fname) ? "download" : fname;
            }
            catch { return "download"; }
        }

        private static string GuessExtensionFromContentType(string? ct)
        {
            return ct?.ToLowerInvariant() switch
            {
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" => ".xlsx",
                "text/plain" => ".txt",
                "text/csv" => ".csv",
                "application/pdf" => ".pdf",
                _ => ".bin"
            };
        }
    }
}
