using Microsoft.EntityFrameworkCore;
using TalentTrack.Application.DTOs.Dashboard;
using TalentTrack.Application.Interfaces;
using TalentTrack.Domain.Entities;
using TalentTrack.Infrastructure.Data;

namespace TalentTrack.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var today = DateTime.UtcNow.Date;

        return new DashboardSummaryDto
        {
            TotalTrainees =
                await _context.Users
                    .CountAsync(x => x.RoleId == 4),

            TotalMentors =
                await _context.Users
                    .CountAsync(x => x.RoleId == 3),

            TotalPlaced =
                await _context.Users
                    .CountAsync(x => x.IsPlaced),

            TotalUnplaced =
                await _context.Users
                    .CountAsync(x =>
                        !x.IsPlaced &&
                        x.RoleId == 4),

            TodayAttendanceCount =
                await _context.Attendances
                    .CountAsync(x => x.Date.Date == today)
        };
    }

    public async Task<List<DepartmentStatsDto>>
        GetDepartmentStatsAsync()
    {
        return await _context.Users
            .Where(x => x.RoleId == 4 &&
                        x.Department != null)
            .GroupBy(x => x.Department!.Name)
            .Select(g => new DepartmentStatsDto
            {
                DepartmentName = g.Key,
                TraineeCount = g.Count()
            })
            .ToListAsync();
    }

    public async Task<List<MentorStatsDto>>
        GetMentorStatsAsync()
    {
        return await _context.MentorAssignments
            .Include(x => x.Mentor)
            .GroupBy(x => x.Mentor!.FullName)
            .Select(g => new MentorStatsDto
            {
                MentorName = g.Key,
                TraineeCount = g.Count()
            })
            .ToListAsync();
    }

    public async Task<List<User>> GetRecentPlacementsAsync()
    {
        return await _context.Users
            .Where(x => x.IsPlaced)
            .OrderByDescending(x => x.PlacementDate)
            .Take(5)
            .ToListAsync();
    }
}