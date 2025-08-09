using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CSharp_DiffCompare.Extractors
{
    public class TextExtractor : ITextExtractor
    {
        public async Task<string> ExtractTextAsync(string path, CancellationToken ct)
        {
            // Try UTF8, fall back to default
            using var fs = File.OpenRead(path);
            using var sr = new StreamReader(fs, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            var content = await sr.ReadToEndAsync();
            return content;
        }
    }
}
