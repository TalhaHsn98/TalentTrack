using Microsoft.EntityFrameworkCore;
using TalentTrack.Application.Interfaces;
using TalentTrack.Domain.Entities;
using TalentTrack.Infrastructure.Data;

namespace TalentTrack.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetTraineesAsync()
    {
        return await _context.Users
            .Include(x => x.Department)
            .Where(x => x.RoleId == 4)
            .ToListAsync();
    }

    public async Task<List<User>> GetMentorsAsync()
    {
        return await _context.Users
            .Where(x => x.RoleId == 3)
            .ToListAsync();
    }
    public async Task<User?> GetTraineeByIdAsync(int id)
    {
        return await _context.Users
            .Include(x => x.Department)
            .FirstOrDefaultAsync(
                x => x.Id == id
                && x.RoleId == 4
            );
    }

    public async Task<List<TraineeProject>>
    GetTraineeProjectsAsync(int traineeId)
    {
        return await _context.TraineeProjects
            .Include(x => x.Project)
            .Where(x => x.TraineeId == traineeId)
            .ToListAsync();
    }

    public async Task<List<TraineeSkill>>
    GetTraineeSkillsAsync(int traineeId)
    {
        return await _context.TraineeSkills
            .Include(x => x.SkillDomain)
            .Where(x => x.TraineeId == traineeId)
            .ToListAsync();
    }
}