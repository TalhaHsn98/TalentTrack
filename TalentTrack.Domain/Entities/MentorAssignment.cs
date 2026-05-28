using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentTrack.Domain.Entities
{
    public class MentorAssignment
    {
        public int Id { get; set; }

        public int MentorId { get; set; }

        public User? Mentor { get; set; }

        public int TraineeId { get; set; }

        public User? Trainee { get; set; }

        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    }
}
