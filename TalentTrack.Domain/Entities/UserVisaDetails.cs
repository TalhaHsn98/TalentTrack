namespace TalentTrack.Domain.Entities;

public class UserVisaDetail
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public string VisaStatus { get; set; } = string.Empty;

    public DateTime? VisaStartDate { get; set; }

    public DateTime? VisaEndDate { get; set; }

    public bool IsActive { get; set; } = true;
}