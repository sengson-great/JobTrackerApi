using System.Collections.Generic;

namespace JobTrackerApi.Models;

public class JobStats
{
    public int Total { get; set; }
    public List<StatusCount> ByStatus { get; set; } = new();
    public double InterviewRate { get; set; }
    public double OfferRate { get; set; }
    public double ResponseRate { get; set; }
    public decimal? AverageSalary { get; set; }
}

public class StatusCount
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}
