using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentTrack.Domain.Entities
{
    public class MockInterview
    {
        public int Id { get; set; }

        public int TraineeId { get; set; }

        public User Trainee { get; set; } = null!;

        public int TakenByUserId { get; set; }

        public User TakenByUser { get; set; } = null!;

        public int OverallScore { get; set; }

        public string Feedback { get; set; } = string.Empty;

        public DateTime Date { get; set; }
    }
}
