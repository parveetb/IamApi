using System.ComponentModel.DataAnnotations;

namespace IAM.Application.Models.Members
{
    public class UpsertMemberViewModel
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
        public UpsertUserViewModel? User { get; set; }
    }
}
