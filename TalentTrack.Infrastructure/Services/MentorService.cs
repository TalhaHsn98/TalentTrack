using Microsoft.EntityFrameworkCore;
using TalentTrack.Application.DTOs.Mentor;
using TalentTrack.Application.Interfaces;
using TalentTrack.Domain.Entities;
using TalentTrack.Infrastructure.Data;

namespace TalentTrack.Infrastructure.Services;

public class MentorService : IMentorService
{
    private readonly ApplicationDbContext _context;

    public MentorService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AssignMentorAsync(
        AssignMentorDto request)
    {
        var assignment = new MentorAssignment
        {
            MentorId = request.MentorId,
            TraineeId = request.TraineeId
        };

        _context.MentorAssignments.Add(assignment);

        await _context.SaveChangesAsync();
    }

    public async Task<List<User>> GetMentorTraineesAsync(
        int mentorId)
    {
        var traineeIds = await _context.MentorAssignments
            .Where(x => x.MentorId == mentorId)
            .Select(x => x.TraineeId)
            .ToListAsync();

        return await _context.Users
            .Where(x => traineeIds.Contains(x.Id))
            .Include(x => x.Department)
            .ToListAsync();
    }
}