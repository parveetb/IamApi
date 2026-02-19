using IAM.Domain.Persistence;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAM.Domain.Entities
{

    [Table("User")]
    public class User : EntityBase
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected set; }

        [Required]
        public int CustomerNumber { get; protected set; }

        public virtual Member Member { get; protected set; }

        [Required]
        public Guid IdpObjectId { get; protected set; }

        [Required]
        [MaxLength(75)]
        [Column(TypeName = "nvarchar(75)")]
        public string Email { get; protected set; }

        [MaxLength(30)]
        [Column(TypeName = "varchar(30)")]
        public string? AuthenticationPhoneNumber { get; protected set; }

        [Required]
        public int AccountStatusTypeId { get; protected set; }
        public virtual AccountStatusType AccountStatusType { get; protected set; }

        public virtual ICollection<UserUniqueIdentifier>? UserUniqueIdentifiers { get; protected set; }

        public virtual ICollection<UserConsent>? UserApplicationConsents { get; protected set; }

        [Obsolete("For Entity Framework Only", true)]
        public User()
        {
        }

        public User(Guid idpObjectId, int customerNumber,  string email, string? authenticationPhoneNumber)
        {
            IdpObjectId = idpObjectId;
            CustomerNumber = customerNumber;
            AuthenticationPhoneNumber = authenticationPhoneNumber;
            Email = email;
        }

        public User(int id, Guid idpObjectId, int customerNumber, string email, string? authenticationPhoneNumber, int accountStatusTypeId)
        {
            Id = id;
            IdpObjectId = idpObjectId;
            CustomerNumber = customerNumber;
            AuthenticationPhoneNumber = authenticationPhoneNumber;
            Email = email;
            AccountStatusTypeId = accountStatusTypeId;
        }

        public User(Guid idpObjectId, int customerNumber, string email, string? authenticationPhoneNumber, AccountStatusType statusType)
        {
            IdpObjectId = idpObjectId;
            CustomerNumber = customerNumber;
            AuthenticationPhoneNumber = authenticationPhoneNumber;
            Email = email;
            AccountStatusType = statusType;
        }
    }
}
