namespace TalentTrack.Application.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalTrainees { get; set; }

    public int TotalMentors { get; set; }

    public int TotalPlaced { get; set; }

    public int TotalUnplaced { get; set; }

    public int TodayAttendanceCount { get; set; }
}