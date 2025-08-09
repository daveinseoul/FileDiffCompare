using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace CSharp_DiffCompare.Extractors
{
    public class PdfExtractor : ITextExtractor
    {
        public Task<string> ExtractTextAsync(string path, CancellationToken ct)
        {
            var sb = new StringBuilder();
            using var pdf = PdfDocument.Open(path);
            foreach (var page in pdf.GetPages())
            {
                sb.AppendLine($"# Page {page.Number}");
                sb.AppendLine(page.Text);
                sb.AppendLine();
            }
            return Task.FromResult(sb.ToString());
        }
    }
}
