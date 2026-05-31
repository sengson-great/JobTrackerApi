using Microsoft.EntityFrameworkCore;
using JobTrackerApi.Models;

namespace JobTrackerApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<JobApplication> JobApplications { get; set; }
    public DbSet<InterviewQuestion> InterviewQuestions { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed sample data
        modelBuilder.Entity<JobApplication>().HasData(
            new JobApplication 
            { 
                Id = 1, 
                Company = "TechCorp", 
                Position = "Junior C# Developer",
                Status = "Interviewing",
                DateApplied = DateTime.UtcNow.AddDays(-5),
                FollowUpDate = DateTime.UtcNow.AddDays(2),
                IsRemote = true,
                Notes = "Great culture, seemed interested in my background"
            },
            new JobApplication 
            { 
                Id = 2, 
                Company = "StartupXYZ", 
                Position = "Backend Engineer",
                Status = "Applied",
                DateApplied = DateTime.UtcNow.AddDays(-2),
                IsRemote = true,
                ResumeVersion = "v2_focused_on_API"
            },
            new JobApplication 
            { 
                Id = 3, 
                Company = "EnterpriseCo", 
                Position = ".NET Developer",
                Status = "Rejected",
                DateApplied = DateTime.UtcNow.AddDays(-10),
                IsRemote = false,
                Location = "Chicago, IL",
                Notes = "Rejected at resume screen - need more experience"
            }
        );
    }
}