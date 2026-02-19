namespace IAM.Application.Exceptions;

public class ProvisioningException : Exception
{
    public ProvisioningException(string errorCode, string errorDescription) : base(message: $"Error Number: {errorCode} \r\n Message: {errorDescription}")
    {
    }
}
