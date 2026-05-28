using Microsoft.EntityFrameworkCore;
using TalentTrack.Application.DTOs.Attendance;
using TalentTrack.Application.Interfaces;
using TalentTrack.Domain.Entities;
using TalentTrack.Infrastructure.Data;

namespace TalentTrack.Infrastructure.Services;

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _context;

    public AttendanceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> MarkAttendanceAsync(
        MarkAttendanceDto request)
    {
        var today = DateTime.UtcNow.Date;

        var alreadyMarked =
            await _context.Attendances
            .AnyAsync(x =>
                x.UserId == request.UserId &&
                x.Date.Date == today);

        if (alreadyMarked)
        {
            return "Attendance already marked today";
        }

        var attendance = new Attendance
        {
            UserId = request.UserId,
            Date = today,
            LoginTime = DateTime.UtcNow,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            DeviceInfo = request.DeviceInfo,
            IsPresent = true
        };

        _context.Attendances.Add(attendance);

        await _context.SaveChangesAsync();

        return "Attendance marked successfully";
    }

    public async Task<List<Attendance>> GetUserAttendanceAsync(
        int userId)
    {
        return await _context.Attendances
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Date)
            .ToListAsync();
    }

    public async Task<List<Attendance>> GetAllAttendanceAsync()
    {
        return await _context.Attendances
            .Include(x => x.User)
            .OrderByDescending(x => x.Date)
            .ToListAsync();
    }
}