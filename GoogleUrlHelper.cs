using System;
using System.Web;

namespace CSharp_DiffCompare.Services
{
    public static class GoogleUrlHelper
    {
        /// <summary>
        /// Turns common Google Docs/Sheets links into export links for public files.
        /// Docs -> .docx, Sheets -> .xlsx, else returns original.
        /// </summary>
        public static string TryToExportUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return url;
            if (!url.Contains("docs.google.com", StringComparison.OrdinalIgnoreCase)) return url;

            // normalize
            var u = url.Split('?')[0];

            // Docs pattern: /document/d/{id}/
            if (u.Contains("/document/"))
            {
                var id = ExtractId(u, "/document/d/");
                if (id != null)
                    return $"https://docs.google.com/document/d/{id}/export?format=docx";
            }
            // Sheets pattern: /spreadsheets/d/{id}/
            if (u.Contains("/spreadsheets/"))
            {
                var id = ExtractId(u, "/spreadsheets/d/");
                if (id != null)
                    return $"https://docs.google.com/spreadsheets/d/{id}/export?format=xlsx";
            }
            return url;
        }

        private static string? ExtractId(string url, string pivot)
        {
            try
            {
                var idx = url.IndexOf(pivot, StringComparison.OrdinalIgnoreCase);
                if (idx < 0) return null;
                var start = idx + pivot.Length;
                var end = url.IndexOf('/', start);
                if (end < 0) end = url.Length;
                var id = url.Substring(start, end - start);
                return HttpUtility.UrlDecode(id);
            }
            catch { return null; }
        }
    }
}
