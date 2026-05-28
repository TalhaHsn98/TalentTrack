using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentTrack.Domain.Entities
{
    public class TraineeSkill
    {
        public int Id { get; set; }

        public int TraineeId { get; set; }

        public User Trainee { get; set; } = null!;

        public int SkillDomainId { get; set; }

        public SkillDomain SkillDomain { get; set; } = null!;
    }
}
