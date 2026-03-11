using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Enums;

namespace Rafiq.Domain.Entities.Medical
{
    public class Exercise : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string ShortSummary { get; set; } = string.Empty;
        public string FullDescription { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        
        public Trimester TargetTrimester { get; set; }
    }
}
