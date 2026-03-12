using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Application.DTOs.Foods
{
    public class FoodDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public FoodCategory Category { get; set; }
    }
}
