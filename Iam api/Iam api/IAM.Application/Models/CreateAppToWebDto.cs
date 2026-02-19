using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace IAM.Application.Models;

public class CreateAppToWebDto
{
    [Required(ErrorMessage = "The redirect_uri property is required.")]
    [JsonPropertyName("redirect_uri")]
    public string RedirectUri { get; set; }
}