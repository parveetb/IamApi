namespace IAM.Application.Models.MembersApi
{
    public class PersonDto
    {
        public string Forename { get; set; }

        public string Surname { get; set; }

        public string EmailAddress { get; set; }

        public DateTime DateOfBirth { get; set; }

        public int? CurrentEmployerId { get; set; }

        public AddressDto? Address { get; set; }
    }
}
