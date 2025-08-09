using ClosedXML.Excel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CSharp_DiffCompare.Extractors
{
    public class ExcelExtractor : ITextExtractor
    {
        public Task<string> ExtractTextAsync(string path, CancellationToken ct)
        {
            var sb = new StringBuilder();
            using var wb = new XLWorkbook(path);
            foreach (var ws in wb.Worksheets)
            {
                sb.AppendLine($"# Sheet: {ws.Name}");
                foreach (var row in ws.RangeUsed().Rows())
                {
                    bool first = true;
                    foreach (var cell in row.Cells())
                    {
                        if (!first) sb.Append('\t');
                        sb.Append(cell.GetFormattedString());
                        first = false;
                    }
                    sb.AppendLine();
                }
                sb.AppendLine();
            }
            return Task.FromResult(sb.ToString());
        }
    }
}
