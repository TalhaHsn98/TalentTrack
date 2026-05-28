using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentTrack.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public int RoleId { get; set; }

        public Role? Role { get; set; }

        // Only trainees will have department
        public int? DepartmentId { get; set; }

        public Department? Department { get; set; }

        public bool IsPlaced { get; set; }

        public string? PlacementCompany { get; set; }

        public decimal? Package { get; set; }

        public DateTime? PlacementDate { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime DateOfJoining { get; set; }

        public DateTime? TransitionStartDate { get; set; }

        public DateTime? MarketingStartDate { get; set; }

        public UserVisaDetail? VisaDetail { get; set; }

    }
}
