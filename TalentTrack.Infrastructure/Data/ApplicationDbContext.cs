using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentTrack.Domain.Entities;

namespace TalentTrack.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Role> Roles => Set<Role>();

        public DbSet<Department> Departments => Set<Department>();

        public DbSet<MentorAssignment> MentorAssignments => Set<MentorAssignment>();

        public DbSet<Attendance> Attendances => Set<Attendance>();

        public DbSet<Project> Projects { get; set; }

        public DbSet<TraineeProject> TraineeProjects { get; set; }

        public DbSet<SkillDomain> SkillDomains { get; set; }

        public DbSet<TraineeSkill> TraineeSkills { get; set; }

        public DbSet<EvaluationCriteria> EvaluationCriteria { get; set; }

        public DbSet<MockInterview> MockInterviews { get; set; }

        public DbSet<MockInterviewScore> MockInterviewScores { get; set; }

        public DbSet<UserVisaDetail>
    UserVisaDetails
        { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "CEO" },
                new Role { Id = 2, Name = "Admin" },
                new Role { Id = 3, Name = "Mentor" },
                new Role { Id = 4, Name = "Trainee" }
            );

            // Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Training" },
                new Department { Id = 2, Name = "Transition" },
                new Department { Id = 3, Name = "Marketing" }
            );

            // Mentor Relationships
            modelBuilder.Entity<MentorAssignment>()
                .HasOne(ma => ma.Mentor)
                .WithMany()
                .HasForeignKey(ma => ma.MentorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MentorAssignment>()
                .HasOne(ma => ma.Trainee)
                .WithMany()
                .HasForeignKey(ma => ma.TraineeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MockInterview>()
                .HasOne(x => x.Trainee)
                .WithMany()
                .HasForeignKey(x => x.TraineeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MockInterview>()
                .HasOne(x => x.TakenByUser)
                .WithMany()
                .HasForeignKey(x => x.TakenByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(x => x.VisaDetail)
                .WithOne(x => x.User)
                .HasForeignKey<UserVisaDetail>(
                    x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Static password hash for Password123
            var passwordHash =
                "$2a$11$Q0Jw6X6M2M1m8kG6rT5l4eL1W3xR9lBzZ5Y8y5z7Q2q1c7Xr9kL1K";

            // Mentors
            modelBuilder.Entity<User>().HasData(

                new User
                {
                    Id = 1,
                    FullName = "Jibin",
                    Email = "jibin@inrika.com",
                    PasswordHash = passwordHash,
                    RoleId = 3,
                    IsPlaced = false,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },

                new User
                {
                    Id = 2,
                    FullName = "Anudeep",
                    Email = "anudeep@inrika.com",
                    PasswordHash = passwordHash,
                    RoleId = 3,
                    IsPlaced = false,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },

                new User
                {
                    Id = 3,
                    FullName = "Vash",
                    Email = "vash@inrika.com",
                    PasswordHash = passwordHash,
                    RoleId = 3,
                    IsPlaced = false,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },

                new User
                {
                    Id = 4,
                    FullName = "Gurjeet",
                    Email = "gurjeet@inrika.com",
                    PasswordHash = passwordHash,
                    RoleId = 3,
                    IsPlaced = false,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                }
            );

            // Trainees
            var traineeNames = new[]
            {
        "Aarav", "Vihaan", "Aditya", "Arjun", "Krish",
        "Sai", "Rohan", "Rahul", "Ayaan", "Karan",
        "Dev", "Yash", "Harsh", "Nikhil", "Aryan",
        "Ishaan", "Manav", "Varun", "Akash", "Neel",
        "Ritik", "Suraj", "Aman", "Rajat", "Abhinav",
        "Siddharth", "Tanish", "Pranav", "Kabir", "Dhruv",
        "Mohit", "Tarun", "Rishi", "Samarth", "Piyush",
        "Rakesh", "Ankit", "Naveen", "Deepak", "Kishore"
    };

            var trainees = new List<User>();

            for (int i = 0; i < traineeNames.Length; i++)
            {
                int departmentId;

                if (i < 13)
                    departmentId = 1;
                else if (i < 26)
                    departmentId = 2;
                else
                    departmentId = 3;

                trainees.Add(new User
                {
                    Id = i + 5,
                    FullName = traineeNames[i],
                    Email = $"{traineeNames[i].ToLower()}@inrika.com",
                    PasswordHash = passwordHash,
                    RoleId = 4,
                    DepartmentId = departmentId,
                    IsPlaced = i < 20,
                    PlacementCompany =
                        i < 20 ? "TechNova Solutions" : null,
                    Package =
                        i < 20 ? 65000 + (i * 1000) : null,
                    PlacementDate =
                        i < 20
                            ? new DateTime(2026, 1, 1).AddDays(-i)
                            : null,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                });
            }

            modelBuilder.Entity<User>().HasData(trainees);

            // Mentor Assignments
            var assignments = new List<MentorAssignment>();

            int traineeId = 5;

            for (int mentorId = 1; mentorId <= 4; mentorId++)
            {
                for (int i = 0; i < 10; i++)
                {
                    assignments.Add(new MentorAssignment
                    {
                        Id = assignments.Count + 1,
                        MentorId = mentorId,
                        TraineeId = traineeId,
                        AssignedDate = new DateTime(2026, 1, 1)
                    });

                    traineeId++;
                }
            }

            modelBuilder.Entity<MentorAssignment>()
                .HasData(assignments);
            modelBuilder.Entity<Project>().HasData(

    new Project
    {
        Id = 1,
        Name = "Trade Finance Portal",
        Description =
            "Enterprise LC processing platform",
        TechStack =
            ".NET 8, React, SQL Server",
        IsActive = true
    },

    new Project
    {
        Id = 2,
        Name = "AI Copilot Dashboard",
        Description =
            "Executive analytics AI platform",
        TechStack =
            "React, OpenAI, ASP.NET Core",
        IsActive = true
    },

    new Project
    {
        Id = 3,
        Name = "Healthcare Claims API",
        Description =
            "Healthcare workflow automation",
        TechStack =
            "C#, Azure, REST APIs",
        IsActive = true
    }
);

            modelBuilder.Entity<TraineeProject>()
    .HasData(

    new TraineeProject
    {
        Id = 1,
        TraineeId = 5,
        ProjectId = 1,
        AssignedDate =
            new DateTime(2026, 1, 10)
    },

    new TraineeProject
    {
        Id = 2,
        TraineeId = 5,
        ProjectId = 2,
        AssignedDate =
            new DateTime(2026, 2, 1)
    },

    new TraineeProject
    {
        Id = 3,
        TraineeId = 6,
        ProjectId = 3,
        AssignedDate =
            new DateTime(2026, 2, 12)
    }
);


            modelBuilder.Entity<SkillDomain>()
    .HasData(

    new SkillDomain
    {
        Id = 1,
        Name = "Banking",
        IsActive = true
    },

    new SkillDomain
    {
        Id = 2,
        Name = "Healthcare",
        IsActive = true
    },

    new SkillDomain
    {
        Id = 3,
        Name = "Systems",
        IsActive = true
    },

    new SkillDomain
    {
        Id = 4,
        Name = "Finance",
        IsActive = true
    },

    new SkillDomain
    {
        Id = 5,
        Name = "AI",
        IsActive = true
    }
);

            modelBuilder.Entity<TraineeSkill>()
    .HasData(

    new TraineeSkill
    {
        Id = 1,
        TraineeId = 5,
        SkillDomainId = 1
    },

    new TraineeSkill
    {
        Id = 2,
        TraineeId = 5,
        SkillDomainId = 3
    },

    new TraineeSkill
    {
        Id = 3,
        TraineeId = 5,
        SkillDomainId = 5
    },

    new TraineeSkill
    {
        Id = 4,
        TraineeId = 6,
        SkillDomainId = 2
    },

    new TraineeSkill
    {
        Id = 5,
        TraineeId = 6,
        SkillDomainId = 5
    }
);

        }
    }
}
