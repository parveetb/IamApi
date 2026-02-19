using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IAM.Domain.Persistence;

namespace IAM.Domain.Entities
{
    [Table("UserConsent")]
    public class UserConsent : EntityBase
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected set; }

        [Required]
        public int UserId { get; protected set; }
        public virtual User User { get; protected set; }

        [Required]
        public int ConsentVersionId { get; protected set; }
        public virtual ConsentVersion ConsentVersion { get; protected set; }

        [Obsolete("For Entity Framework Only", true)]
        public UserConsent()
        {
        }

        public UserConsent(int userId, int consentVersionId)
        {
            UserId = userId;
            ConsentVersionId = consentVersionId;
        }
    }
}
