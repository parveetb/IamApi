using System.ComponentModel.DataAnnotations;

namespace IAM.Api.Models.Members
{
    public class B2cUserViewModel
    {
        [Required]
        public Guid IdpObjectId { get; set; }

        [Required]
        public int CustomerNumber { get; set; }

        public string? Email { get; set; }

        public string? AuthenticationPhoneNumber { get; set; }
    }
}
