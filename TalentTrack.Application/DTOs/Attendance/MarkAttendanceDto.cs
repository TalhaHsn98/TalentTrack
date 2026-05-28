namespace TalentTrack.Application.DTOs.Attendance;

public class MarkAttendanceDto
{
    public int UserId { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public string? DeviceInfo { get; set; }
}