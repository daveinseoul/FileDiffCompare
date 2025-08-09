using System.Threading;
using System.Threading.Tasks;

namespace CSharp_DiffCompare.Extractors
{
    public interface ITextExtractor
    {
        Task<string> ExtractTextAsync(string path, CancellationToken ct);
    }
}
