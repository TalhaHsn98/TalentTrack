using Microsoft.EntityFrameworkCore;
using TalentTrack.Application.DTOs.Placement;
using TalentTrack.Application.Interfaces;
using TalentTrack.Domain.Entities;
using TalentTrack.Infrastructure.Data;

namespace TalentTrack.Infrastructure.Services;

public class PlacementService : IPlacementService
{
    private readonly ApplicationDbContext _context;

    public PlacementService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> MarkPlacementAsync(
        UpdatePlacementDto request)
    {
        var trainee = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == request.TraineeId);

        if (trainee == null)
        {
            return "Trainee not found";
        }

        trainee.IsPlaced = true;
        trainee.PlacementCompany = request.PlacementCompany;
        trainee.Package = request.Package;
        trainee.PlacementDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return "Placement updated successfully";
    }

    public async Task<List<User>> GetPlacedTraineesAsync()
    {
        return await _context.Users
            .Include(x => x.Department)
            .Where(x => x.IsPlaced)
            .ToListAsync();
    }

    public async Task<List<User>> GetUnplacedTraineesAsync()
    {
        return await _context.Users
            .Include(x => x.Department)
            .Where(x => !x.IsPlaced &&
                        x.RoleId == 4)
            .ToListAsync();
    }
}