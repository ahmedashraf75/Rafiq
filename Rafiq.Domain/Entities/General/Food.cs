using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Domain.Entities.General
{
    public class Food : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public string Benefits { get; set; } = string.Empty;
        public string BenefitsAr { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public FoodCategory Category { get; set; }
        // Optional: recommend this food for a specific trimester (null = good for all)
        public Trimester? RecommendedTrimester { get; set; }
    }
}
