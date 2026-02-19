using System.ComponentModel.DataAnnotations;

namespace IAM.Application.Models.Members
{
    public class UpsertUserViewModel
    {
        [Required]
        public Guid? IdpObjectId { get; set; }

        [Required]
        public string? Email { get; set; }

        public string? AuthenticationPhoneNumber { get; set; }

        [Required]
        [Range(1, 3)]
        public int? UserStatusTypeId { get; set; }
    }
}
