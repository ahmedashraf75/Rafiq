using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Community;
using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Users
{
    public class MotherProfile : BaseEntity
    {

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;


        //we will add the bookmark feature later 
        public bool IsPregnant { get; set; }
        public DateTime? PregnancyDueDate { get; set; }
        public string? Bio { get; set; }        
       

        
        public ICollection<Child> Children { get; set; } = new List<Child>();
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<SavedPost> SavedPosts { get; set; } = new List<SavedPost>();
        public ICollection<CommentLike> CommentLikes { get; set; } = new List<CommentLike>();
        public ICollection<PostpartumSurvey> PostpartumSurveys { get; set; } = new List<PostpartumSurvey>();
        public ICollection<Memory> Memories { get; set; } = new List<Memory>();
        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
