using System.ComponentModel.DataAnnotations;

namespace IAM.Api.Models.SeedingData
{
    public class AddUserSeedDataViewModel
    {
        [Required]
        public string? Email { get; set; }

        public string? AuthenticationPhoneNumber { get; set; }

        [Required]
        [Range(1, 3)]
        public int? UserStatusTypeId { get; set; }
    }
}
