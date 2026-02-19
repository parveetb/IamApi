using System.ComponentModel.DataAnnotations;

namespace IAM.Api.Models
{
    /// <summary>
    /// View model for adding Unique Id.
    /// </summary>
    public class AddUniqueIdViewModel
    {
        /// <summary>
        /// Name of the application to which the Unique Id is created.
        /// </summary>
        [Required]
        public string ApplicationName { get; set; } = string.Empty;

        /// <summary>
        /// Unique Identifier value for a specific user and application
        /// </summary>
        [Required]
        public Guid UniqueId { get; set; }
    }
}
