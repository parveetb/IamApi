namespace IAM.Application.Models
{
    public class ApplicationDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string ExternalId { get; set; }

        public string? ProvisioningServiceName { get; set; }

        public List<ConsentVersionDto>? ConsentVersions { get; set; }
    }
}
