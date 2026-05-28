using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentTrack.Domain.Entities
{

    public class Attendance
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public DateTime Date { get; set; }

        public DateTime LoginTime { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string? DeviceInfo { get; set; }

        public bool IsPresent { get; set; }
    }
}
