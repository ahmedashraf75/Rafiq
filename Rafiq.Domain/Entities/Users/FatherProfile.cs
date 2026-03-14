using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Users
{
    public class FatherProfile : BaseEntity
    {
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public string PartnerEmail { get; set; } = string.Empty;
        public bool IsConnectionApproved { get; set; }

        public Guid? LinkedMotherProfileId { get; set; }
        public MotherProfile? LinkedMotherProfile { get; set; }

        // FCM token for push notifications — updated by the mobile app on login/startup
        public string? FcmDeviceToken { get; set; }
    }
}
