using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IAM.Domain.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IAM.Domain.Entities
{
    [Table("Member")]
    public class Member : EntityBase
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CustomerNumber { get; protected set; }

        public virtual User? User { get; protected set; }

        [Required]
        [MaxLength(30)]
        [Column(TypeName = "nvarchar(30)")]
        public string FirstName { get; protected set; }

        [Required]
        [MaxLength(45)]
        [Column(TypeName = "nvarchar(45)")]
        public string LastName { get; protected set; }

        [Column(TypeName = "Date")]
        public DateTime? DateOfBirth { get; protected set; }


        [MaxLength(9)]
        [Column(TypeName = "varchar(9)")]
        public string? NINumber { get; protected set; }


        [MaxLength(25)]
        [Column(TypeName = "varchar(25)")]
        public string? Postcode { get; protected set; }

        [Obsolete("For Entity Framework Only", true)]
        public Member()
        {
        }

        public Member(int customerNumber, string firstname, string lastName)
        {
            CustomerNumber = customerNumber;
            FirstName = firstname;
            LastName = lastName;
        }

        public Member(int customerNumber, string firstname, string lastName, DateTime? dateOfBirth,
            string? niNumber, string? postcode, User user)
        {
            CustomerNumber = customerNumber;
            FirstName = firstname;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            NINumber = niNumber;
            Postcode = postcode;
            User = user;
        }
    }
}
