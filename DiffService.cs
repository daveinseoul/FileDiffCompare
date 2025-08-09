using DiffPlex.DiffBuilder;
using DiffPlex.DiffBuilder.Model;
using System.Linq;
using System.Text;

namespace CSharp_DiffCompare.Services
{
    public class DiffService
    {
        public SideBySideDiffModel BuildSideBySide(string oldText, string newText)
        {
            var builder = new SideBySideDiffBuilder(new DiffPlex.Differ());
            return builder.BuildDiffModel(oldText ?? "", newText ?? "");
        }

        public bool HasDifferences(SideBySideDiffModel model)
        {
            bool leftChanged = model.OldText.Lines.Any(l => l.Type != ChangeType.Unchanged);
            bool rightChanged = model.NewText.Lines.Any(l => l.Type != ChangeType.Unchanged);
            return leftChanged || rightChanged;
        }

        public string Summarize(SideBySideDiffModel model)
        {
            int ins = model.NewText.Lines.Count(l => l.Type == ChangeType.Inserted);
            int del = model.OldText.Lines.Count(l => l.Type == ChangeType.Deleted);
            int mod = model.NewText.Lines.Count(l => l.Type == ChangeType.Modified);
            return $"Inserted: {ins}, Deleted: {del}, Modified: {mod}";
        }
    }
}
