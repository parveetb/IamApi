namespace IAM.Application.Models.IdentityProvider
{
    public class IdentityDto
    {
        public Guid Id { get; set; }

        public string DisplayName { get; set; }

        public string GivenName { get; set; }

        public string PostalCode { get; set; }

        public string Surname { get; set; }

        public string AuthenticationEmail { get; set; }

        public string PhoneNumber { get; set; }
    }
}
