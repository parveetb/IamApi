namespace IAM.Api.Models
{
    /// <summary>
    /// View model for adding consent.
    /// </summary>
    public class AddConsentViewModel
    {
        /// <summary>
        /// Name of the application to which the consent is given.
        /// </summary>
        public string ApplicationName { get; set; } = string.Empty;

        /// <summary>
        /// Customer number of the user the consenting
        /// </summary>
        public int CustomerNumber { get; set; }

        /// <summary>
        /// Provision user to 3rd party system if available.
        /// </summary>
        public bool ProvisionUser { get; set; } = false;
    }
}
