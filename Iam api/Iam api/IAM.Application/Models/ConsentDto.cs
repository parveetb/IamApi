namespace IAM.Application.Models
{
    public class ConsentDto
    {
        public bool IsConsented { get; set; }

        public DateTimeOffset? ConsentedDate { get; set; }

        public Guid? UniqueIdentifier { get; set; }
    }
}
