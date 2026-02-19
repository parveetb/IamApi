namespace IAM.Application.Models.Nudge
{
    public class NudgeRequestStatusResult
    {
        public TotalChanges TotalChanges { get; set; }
        public List<NudgeRequestStatusError>? Errors { get; set; }
        public required string RequestStatus { get; set; }
    }

    public class NudgeRequestStatusError
    {
        public string? UniqueIdentifier { get; set; }
        public string? Property { get; set; }
        public string? Message { get; set; }
    }

    public class TotalChanges
    {
        public int SuccessfulUsers { get; set; }
        public int SuccessfulLeavers { get; set; }
        public int NewUsers { get; set; }
        public int ChangedEmailUsers { get; set; }
        public int ChangedFirstNameUsers { get; set; }
        public int ChangedLastNameUsers { get; set; }
        public int ChangedLeavingDateUsers { get; set; }
        public int UnsuccessfulUsers { get; set; }
        public int UnsuccessfulLeavers { get; set; }
        public DateTime UploadedOn { get; set; }
    }
}
