using TalentTrack.Application.DTOs.Dashboard;
using TalentTrack.Domain.Entities;

namespace TalentTrack.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();

    Task<List<DepartmentStatsDto>> GetDepartmentStatsAsync();

    Task<List<MentorStatsDto>> GetMentorStatsAsync();

    Task<List<User>> GetRecentPlacementsAsync();
}