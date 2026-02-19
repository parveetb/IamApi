using System.ComponentModel.DataAnnotations;

namespace IAM.Application.Models.MembersApi
{
    public class MemberApiDto
    {
        public int CustomerNumber { get; set; }

        [Required]
        public PersonDto Person { get; set; }
    }
}