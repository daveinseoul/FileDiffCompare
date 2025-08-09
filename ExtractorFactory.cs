using System;

namespace CSharp_DiffCompare.Extractors
{
    public static class ExtractorFactory
    {
        public static ITextExtractor Create(string extension)
        {
            return extension.ToLowerInvariant() switch
            {
                ".txt" => new TextExtractor(),
                ".csv" => new TextExtractor(),
                ".docx" => new WordExtractor(),
                ".xlsx" => new ExcelExtractor(),
                ".pdf" => new PdfExtractor(),
                _ => throw new NotSupportedException($"Unsupported file extension: {extension}")
            };
        }
    }
}
