using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentTrack.Application.DTOs.Mentor;
using TalentTrack.Domain.Entities;

namespace TalentTrack.Application.Interfaces
{

    public interface IMentorService
    {
        Task AssignMentorAsync(AssignMentorDto request);

        Task<List<User>> GetMentorTraineesAsync(int mentorId);
    }
}
