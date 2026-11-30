namespace JobTracker.Api.Models;

public enum ApplicationStatus
{
    Pending,
    Applied,
    Interview,
    Rejected,
    Offer
}

public class JobApplication
{
    public int Id { get; set; }
    public required string Company { get; set; }
    public required string Position { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateOnly? AppliedDate { get; set; }
    public string? Notes { get; set; }
}