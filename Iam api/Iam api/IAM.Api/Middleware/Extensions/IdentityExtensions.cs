using System.Security.Claims;

namespace IAM.Api.Middleware.Extensions
{
    public static class IdentityExtensions
    {
        public static string? GetB2cUserId(this ClaimsPrincipal claimsPrincipal)
        {
            return claimsPrincipal.FindFirst("sub")?.Value;
        }

        public static int GetCustomerNumber(this ClaimsPrincipal claimsPrincipal)
        {
            var customerNumber = claimsPrincipal.FindFirst("customer_number")?.Value;
            try
            {
                return Convert.ToInt32(customerNumber);
            }
            catch (Exception ex)
            {
                throw new Exception("Customer number is not a valid number", ex);
            }
        }
    }
}
