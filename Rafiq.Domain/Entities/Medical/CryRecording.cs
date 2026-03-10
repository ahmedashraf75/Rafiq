using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Medical
{
    public class CryRecording : BaseEntity
    {
        public string AudioUrl { get; set; } = string.Empty;
        public string AnalysisResult { get; set; } = string.Empty ;
        public string? Note { get; set; }
        public DateTime UploadedAt { get; set; }



        // i need to stop the deletion of uploaded by from the side of user entity 
        // because if the user is deleted the child entity delete too and all the cry recordings with it
        public Guid UploadedById { get; set; }
        public ApplicationUser UploadedBy { get; set; } = null!;

        public Guid ChildID { get; set; }
        public Child Child { get; set; } = null!;
    }
}
