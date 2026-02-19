using System.ComponentModel.DataAnnotations;

namespace IAM.Application.Models
{
    public class MemberDto
    {
        public int CustomerNumber { get; set; }

        [MaxLength(30)]
        public string FirstName { get; set; }

        [MaxLength(45)]
        public string LastName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(9)]
        public string? NINumber { get; set; }

        [MaxLength(25)]
        public string? Postcode { get; set; }

        public DateTime? LastLoginDateTime { get; set; }

        public UserDto User { get; set; }
    }
}
