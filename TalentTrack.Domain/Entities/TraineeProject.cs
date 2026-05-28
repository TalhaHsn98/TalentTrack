using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentTrack.Domain.Entities
{
    public class TraineeProject
    {
        public int Id { get; set; }

        public int TraineeId { get; set; }

        public User Trainee { get; set; } = null!;

        public int ProjectId { get; set; }

        public Project Project { get; set; } = null!;

        public DateTime AssignedDate { get; set; }
    }
}
