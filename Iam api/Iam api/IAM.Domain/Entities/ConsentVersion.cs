using IAM.Domain.Persistence;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAM.Domain.Entities
{
    [Table("ConsentVersion")]
    public class ConsentVersion : EntityBase
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected set; }

        [Required]
        public int ApplicationId { get; protected set; }
        public virtual Application Application { get; protected set; }

        [Required]
        [Column(TypeName = "decimal(5,1)")]
        public decimal Version { get; protected set; }

        [Required]
        [Column(TypeName = "Date")]
        public DateTime ActivationDate { get; set; }

        public virtual ICollection<UserConsent>? UserApplicationConsents { get; protected set; }

        [Obsolete("For Entity Framework Only", true)]
        public ConsentVersion()
        {
        }

        public ConsentVersion(int applicationId, decimal version, DateTime activationDate)
        {
            ApplicationId = applicationId;
            Version = version;
            ActivationDate = activationDate;
        }
    }
}
