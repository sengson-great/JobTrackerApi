namespace JobTrackerApi.Models
{
    public class JobApplication
    {
        public int Id { get; set; }
        public string Company { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string JobUrl { get; set; } = string.Empty;
        public string Status { get; set; } = "Applied";
        public DateTime DateApplied { get; set; } = DateTime.UtcNow;
        public DateTime? FollowUpDate { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string ResumeVersion { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public decimal? SalaryOffer { get; set; }
        public bool IsRemote { get; set; }
        public string Location { get; set; } = string.Empty;
        public List<InterviewQuestion> InterviewQuestions { get; set; } = new();
    }

    public class InterviewQuestion
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string MyAnswer { get; set; } = string.Empty;
        public int? Rating { get; set; }
        public string Notes { get; set; } = string.Empty;
        public int JobApplicationId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public JobApplication? JobApplication { get; set; }
    }
}