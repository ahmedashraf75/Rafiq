using Rafiq.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Medical
{
    public class Vaccination: BaseEntity
    {
        public string VaccineName { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public DateTime? TakenDate { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string AgeGroup { get; set; } = string.Empty; // e.g., "Birth", "2 Months"
        public bool IsTaken { get; set; } = false;
        public string? Notes { get; set; }






        public Guid ChildID { get; set; }
        public Child Child { get; set; } = null!;
    }
}
