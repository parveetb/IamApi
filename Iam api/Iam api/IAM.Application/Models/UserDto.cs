using System.Text.Json.Serialization;

namespace IAM.Application.Models
{
    public class UserDto
    {
        [JsonIgnore]
        public int Id { get; set; }

        public Guid IdpObjectId { get; set; }

        public string Email { get; set; }

        public string? AuthenticationPhoneNumber { get; set; }

        public int UserStatusTypeId { get; set; }

        public string? UserStatus { get; set; }
    }
}
