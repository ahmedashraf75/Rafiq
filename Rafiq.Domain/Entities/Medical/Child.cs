using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Medical
{
    public class Child : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Nickname { get; set; }

        public ChildGender Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public double? Height { get; set; }
        public double? Weight { get; set; }
        public string? BloodType { get; set; }


        public Guid MotherProfileId { get; set; }
        public MotherProfile MotherProfile { get; set; } = null!;


        public ICollection<CryRecording> CryRecordings { get; set; } = new List<CryRecording>();
        public ICollection<GrowthRecord> GrowthRecords { get; set; } = new List<GrowthRecord>();
        public ICollection<Vaccination> Vaccinations { get; set; } = new List<Vaccination>();

    }
}
