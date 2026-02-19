using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IAM.Domain.Persistence;

namespace IAM.Domain.Entities
{
    [Table("UserUniqueIdentifier")]
    public class UserUniqueIdentifier : EntityBase
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [Required]
        public int ApplicationId { get; set; }
        public virtual Application Application { get; set; }


        [Obsolete("For Entity Framework Only", true)]
        public UserUniqueIdentifier()
        {
        }

        public UserUniqueIdentifier(int userId, int applicationId)
        {
            UserId = userId;
            ApplicationId = applicationId;
        }

        public UserUniqueIdentifier(Guid id, int userId, int applicationId)
        {
            Id = id; 
            UserId = userId;
            ApplicationId = applicationId;
        }
    }
}
