namespace IAM.Application.Exceptions
{
    public class ApplicationExistsException : Exception
    {
        public ApplicationExistsException(string message)
            : base(message)
        {
        }
        public ApplicationExistsException(Exception ex)
            : base("Application Already Exists Exception", ex)
        {
        }
    }
}
