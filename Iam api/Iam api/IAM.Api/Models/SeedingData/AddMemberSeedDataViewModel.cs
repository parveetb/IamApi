using System.ComponentModel.DataAnnotations;

namespace IAM.Api.Models.SeedingData
{
    public class AddMemberSeedDataViewModel
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int? CustomerNumber { get; set; }

        [Required]
        [MaxLength(30)]
        public string? FirstName { get; set; }

        [Required]
        [MaxLength(45)]
        public string? LastName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(9)]
        public string? NINumber { get; set; }

        [MaxLength(25)]
        public string? Postcode { get; set; }

        [Required]
        public AddUserSeedDataViewModel? User { get; set; }
    }
}
