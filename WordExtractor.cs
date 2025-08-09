using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xceed.Words.NET;

namespace CSharp_DiffCompare.Extractors
{
    public class WordExtractor : ITextExtractor
    {
        public Task<string> ExtractTextAsync(string path, CancellationToken ct)
        {
            using var doc = DocX.Load(path);
            var sb = new StringBuilder();
            foreach (var p in doc.Paragraphs)
                sb.AppendLine(p.Text);
            return Task.FromResult(sb.ToString());
        }
    }
}
