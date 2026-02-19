namespace IAM.Application.Models
{
    /// <summary>
    /// model to register a new application in the system
    /// </summary>
    public class CreateApplicationDto
    {
        /// <summary>
        /// User friendly name of the application
        /// </summary>
        required public string Name { get; set; }

        /// <summary>
        /// IDentifier for the application used by B2C. This is typically the Application ID in Azure AD B2C for OIDC applications or the entity id for SAML applications.
        /// </summary>
        required public string ExternalId { get; set; }

        /// <summary>
        ///  Optional property for the name of the provisioning service associated with the application
        /// </summary>
        public string? ProvisioningServiceName { get; set; }
    }
}
