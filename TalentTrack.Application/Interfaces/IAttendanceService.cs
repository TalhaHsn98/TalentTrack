using TalentTrack.Application.DTOs.Attendance;
using TalentTrack.Domain.Entities;

namespace TalentTrack.Application.Interfaces;

public interface IAttendanceService
{
    Task<string> MarkAttendanceAsync(
        MarkAttendanceDto request);

    Task<List<Attendance>> GetUserAttendanceAsync(
        int userId);

    Task<List<Attendance>> GetAllAttendanceAsync();
}