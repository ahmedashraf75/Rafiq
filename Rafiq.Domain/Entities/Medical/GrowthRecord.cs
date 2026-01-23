using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Medical
{
    public class GrowthRecord : BaseEntity
    {
        public DateTime DateMeasured { get; set; }
        public double? HeightCm { get; set; }
        public double? WeightKg { get; set; }

        // ==========================================
        // 3. The OUTPUTS (What the API gives back)
        // ==========================================
        public double? WeightPercentile { get; set; }
        public double? HeightPercentile { get; set; }
        public string? HealthStatus { get; set; }
        public string? RawApiResponse { get; set; }
        public Guid ChildID { get; set; }
        public Child Child { get; set; } = null!;
    }
}


