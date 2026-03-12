using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Domain.Entities.General
{
    public class Food : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public FoodCategory Category { get; set; }
    }
}
