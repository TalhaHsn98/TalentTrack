using TalentTrack.Domain.Entities;

namespace TalentTrack.Application.Interfaces;

public interface IUserService
{
    Task<List<User>> GetTraineesAsync();
    Task<List<User>> GetMentorsAsync();
    Task<User?> GetTraineeByIdAsync(int id);

    Task<List<TraineeProject>>
GetTraineeProjectsAsync(int traineeId);

    Task<List<TraineeSkill>>
GetTraineeSkillsAsync(int traineeId);
}