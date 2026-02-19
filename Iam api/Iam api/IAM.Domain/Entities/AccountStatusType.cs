using IAM.Domain.Attributes;
using IAM.Domain.Extensions;
using IAM.Domain.Persistence;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAM.Domain.Entities
{
    [Table("AccountStatusType")]
    public class AccountStatusType : EntityBase
    {
        private enum AccountStatusTypeEnum
        {
            [IgnoreForSelectList]
            Unknown = 0,
            Active = 1,
            Inactive = 2,
            Suspended = 3,
        }

        public static AccountStatusType Active
        {
            get { return new AccountStatusType(AccountStatusTypeEnum.Active); }
        }

        public static AccountStatusType Inactive
        {
            get { return new AccountStatusType(AccountStatusTypeEnum.Inactive); }
        }

        public static AccountStatusType Suspended
        {
            get { return new AccountStatusType(AccountStatusTypeEnum.Suspended); }
        }

        public virtual ICollection<User>? Users { get; protected set; }

        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false)]
        [MaxLength(45)]
        [Column(TypeName = "varchar(45)")]
        public string Description
        {
            get { return ((AccountStatusTypeEnum)Id).GetDescription(); }
            protected set { }
        }

        [Obsolete("For Entity Framework Only", true)]
        public AccountStatusType()
        {
        }

        private AccountStatusType(AccountStatusTypeEnum statusType)
        {
            Id = (int)statusType;
        }

        public static IEnumerable<AccountStatusType> All()
        {
            return Enum.GetValues(typeof(AccountStatusTypeEnum))
                .Cast<AccountStatusTypeEnum>()
                .Where(c => !c.HasIgnoreForSelectListAttribute())
                .Select(t => new AccountStatusType(t));
        }

        public AccountStatusType(int id) => Id = id;
    }
}
