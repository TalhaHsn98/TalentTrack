using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentTrack.Domain.Entities
{
    public class MockInterviewScore
    {
        public int Id { get; set; }

        public int MockInterviewId { get; set; }

        public MockInterview MockInterview { get; set; } = null!;

        public int EvaluationCriteriaId { get; set; }

        public EvaluationCriteria EvaluationCriteria { get; set; } = null!;

        public int Score { get; set; }
    }
}
