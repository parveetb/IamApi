namespace IAM.Application.Models.IdentityProvider
{
    public record CreateIdpUserDto(int CustomerNumber, string FirstName, string LastName, string Email, DateTime? DateOfBirth, string? NINumber);
}