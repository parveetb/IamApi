namespace IAM.Application.Exceptions
{
    public class ConsentVersionNotFoundException : Exception
    {
        public ConsentVersionNotFoundException()
        {
        }

        public ConsentVersionNotFoundException(string message)
            : base(message)
        {
        }

        public ConsentVersionNotFoundException(Exception ex)
            : base("Consent Version Not Found Exception", ex)
        {
        }
    }
}