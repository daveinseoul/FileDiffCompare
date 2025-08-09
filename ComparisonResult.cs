using System;

namespace CSharp_DiffCompare.Models
{
    public class ComparisonResult
    {
        public DateTime StartedAt { get; set; }
        public DateTime FinishedAt { get; set; }
        public TimeSpan Duration { get; set; }
        public bool HasDifferences { get; set; }
        public string Summary { get; set; } = "";
        public string Html { get; set; } = "";
    }
}
