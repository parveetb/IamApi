namespace IAM.Application.Configuration
{
    public class AzureAdOptions
    {
        public string? Instance { get; set; }

        public Guid ClientId { get; set; }

        public string? Domain { get; set; }

        public Guid TenantId { get; set; }

        public string? B2cPolicy { get; set; }

        public string? ClientSecret { get; set; }

        public string? ExtensionAppClientId { get; set; }
    }
}
