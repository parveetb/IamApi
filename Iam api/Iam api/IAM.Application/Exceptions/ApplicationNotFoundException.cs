namespace IAM.Application.Exceptions
{
    public class ApplicationNotFoundException : Exception
    {
        public ApplicationNotFoundException()
        {
        }

        public ApplicationNotFoundException(string message)
            : base(message)
        {
        }

        public ApplicationNotFoundException(Exception ex)
            : base("Application Not Found Exception", ex)
        {
        }
    }
}
