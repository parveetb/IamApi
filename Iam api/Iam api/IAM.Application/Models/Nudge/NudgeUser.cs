using System.Security.Cryptography;
using System.Text;
using IAM.Application.Models.MembersApi;
using Newtonsoft.Json;

namespace IAM.Application.Models.Nudge
{
    public class NudgeUser
    {
        required public string UniqueIdentifier { get; set; }

        required public string FirstName { get; set; }

        required public string LastName { get; set; }

        required public string Email { get; set; }

        required public string CountryCode { get; set; }

        public string? SsoIdentifier { get; set; }

        public Dictionary<string, string>? AdditionalFields { get; set; }

        public static NudgeUser Create(Guid? userUniqueIdentifier, MemberApiDto memberDto)
        {
            return new NudgeUser
            {
                UniqueIdentifier = userUniqueIdentifier.ToString().ToLower(),
                FirstName = memberDto.Person.Forename,
                LastName = memberDto.Person.Surname,
                Email = memberDto.Person.EmailAddress, // Do we use member api email address, or one they signed in with?
                CountryCode = "GBR",
                AdditionalFields = new Dictionary<string, string>
                {
                    {"CompanyCode", memberDto.Person.CurrentEmployerId?.ToString() ?? "PP Default"}
                }
            };
        }

        public string GenerateHash()
        {
            var input = JsonConvert.SerializeObject(this);
            var data = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            var builder = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                builder.Append(data[i].ToString("x2"));
            }

            return builder.ToString();
        }
    }
}