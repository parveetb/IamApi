using System.Diagnostics.CodeAnalysis;

namespace IAM.Application.Exceptions
{
    [ExcludeFromCodeCoverage]
    public class TooManyRequestsException : Exception
    {
        public TooManyRequestsException()
        {
        }

        public TooManyRequestsException(string message)
            : base(message)
        {
        }

        public TooManyRequestsException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
