using TalentTrack.Application.DTOs.Placement;
using TalentTrack.Domain.Entities;

namespace TalentTrack.Application.Interfaces;

public interface IPlacementService
{
    Task<string> MarkPlacementAsync(
        UpdatePlacementDto request);

    Task<List<User>> GetPlacedTraineesAsync();

    Task<List<User>> GetUnplacedTraineesAsync();
}