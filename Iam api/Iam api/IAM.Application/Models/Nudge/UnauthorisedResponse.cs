namespace IAM.Application.Models.Nudge
{
    public class UnauthorisedResponse
    {
        public Guid ClientId { get; set; }

        required public string Status { get; set; }
    }
}