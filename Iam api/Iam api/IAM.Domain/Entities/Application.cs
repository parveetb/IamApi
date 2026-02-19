using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IAM.Domain.Persistence;
using Microsoft.EntityFrameworkCore;


namespace IAM.Domain.Entities
{
    [Table("Application")]
    public class Application : EntityBase
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual int Id { get; protected set; }

        [Required(AllowEmptyStrings = false)]
        [MaxLength(40)]
        [Column(TypeName = "varchar(40)")]
        public string Name { get; protected set; }

        [Required]
        [MaxLength(40)]
        [Column(TypeName = "varchar(40)")]
        public string ExternalId { get; protected set; }

        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? ProvisioningServiceName { get; set; }

        public virtual ICollection<UserUniqueIdentifier>? UserUniqueIdentifiers { get; protected set; }

        public virtual ICollection<ConsentVersion>? ConsentsVersions { get; protected set; }

        [Obsolete("For Entity Framework Only", true)]
        public Application()
        {
        }

        public Application(string name, string externalId, string? provisioningServiceName)
        {
            Name = name;
            ExternalId = externalId;
            ProvisioningServiceName = provisioningServiceName;
        }

        public Application(int id, string name, string externalId, string? provisioningServiceName)
        {
            Id = id;
            Name = name;
            ExternalId = externalId;
            ProvisioningServiceName = provisioningServiceName;
        }
    }
}
