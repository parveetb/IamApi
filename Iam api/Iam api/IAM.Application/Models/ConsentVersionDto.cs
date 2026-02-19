using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace IAM.Application.Models
{
    public class ConsentVersionDto
    {
        [JsonIgnore]
        public int Id { get; set; }

        [JsonIgnore]
        public int ApplicationId { get; set; }

        public decimal Version { get; set; }

        public DateTime ActivationDate { get; set; }
    }
}
