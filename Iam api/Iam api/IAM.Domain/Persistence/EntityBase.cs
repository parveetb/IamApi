using System.ComponentModel.DataAnnotations;

namespace IAM.Domain.Persistence
{
    public class EntityBase : ITimestampPersistenceAudit
    {
        [Required]
        public DateTime ModifiedTimestamp { get; set; }

        [Required]
        public DateTime CreatedTimestamp { get; set; }
    }
}
