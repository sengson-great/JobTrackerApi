using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobTrackerApi.Data;
using JobTrackerApi.Models;

namespace JobTrackerApi.Services;

public class JobService : IJobService
{
    private readonly AppDbContext _db;

    public JobService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<JobApplication>> GetAllAsync()
    {
        return await _db.JobApplications
            .Include(j => j.InterviewQuestions)
            .OrderByDescending(j => j.DateApplied)
            .ToListAsync();
    }

    public async Task<List<JobApplication>> GetByStatusAsync(string status)
    {
        return await _db.JobApplications
            .Include(j => j.InterviewQuestions)
            .Where(j => j.Status == status)
            .OrderByDescending(j => j.DateApplied)
            .ToListAsync();
    }

    public async Task<List<JobApplication>> GetNeedsFollowupAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _db.JobApplications
            .Where(j => j.FollowUpDate.HasValue && j.FollowUpDate.Value.Date <= today)
            .Where(j => j.Status != "Rejected" && j.Status != "Accepted")
            .ToListAsync();
    }

    public async Task<JobStats> GetStatsAsync()
    {
        var all = await _db.JobApplications.ToListAsync();

        var stats = new JobStats
        {
            Total = all.Count,
            ByStatus = all.GroupBy(j => j.Status)
                .Select(g => new StatusCount { Status = g.Key, Count = g.Count() })
                .ToList(),
            InterviewRate = all.Count > 0 ?
                (double)all.Count(j => j.Status == "Interviewing" || j.Status == "Technical") / all.Count * 100 : 0,
            OfferRate = all.Count > 0 ?
                (double)all.Count(j => j.Status == "Offer") / all.Count * 100 : 0,
            ResponseRate = all.Count > 0 ?
                (double)all.Count(j => j.Status != "Applied") / all.Count * 100 : 0,
            AverageSalary = all.Any(j => j.SalaryOffer.HasValue) ?
                all.Where(j => j.SalaryOffer.HasValue).Average(j => j.SalaryOffer) : null
        };

        return stats;
    }

    public async Task<JobApplication?> GetByIdAsync(int id)
    {
        return await _db.JobApplications
            .Include(j => j.InterviewQuestions)
            .FirstOrDefaultAsync(j => j.Id == id);
    }

    public async Task<JobApplication> CreateAsync(JobApplication newJob)
    {
        newJob.Id = 0;
        newJob.DateApplied = DateTime.UtcNow;

        _db.JobApplications.Add(newJob);
        await _db.SaveChangesAsync();

        return newJob;
    }

    public async Task<bool> UpdateAsync(int id, JobApplication updatedJob)
    {
        var existing = await _db.JobApplications.FindAsync(id);
        if (existing == null)
            return false;

        existing.Company = updatedJob.Company;
        existing.Position = updatedJob.Position;
        existing.JobUrl = updatedJob.JobUrl;
        existing.Status = updatedJob.Status;
        existing.FollowUpDate = updatedJob.FollowUpDate;
        existing.ContactName = updatedJob.ContactName;
        existing.ContactEmail = updatedJob.ContactEmail;
        existing.ResumeVersion = updatedJob.ResumeVersion;
        existing.Notes = updatedJob.Notes;
        existing.SalaryMin = updatedJob.SalaryMin;
        existing.SalaryMax = updatedJob.SalaryMax;
        existing.SalaryOffer = updatedJob.SalaryOffer;
        existing.IsRemote = updatedJob.IsRemote;
        existing.Location = updatedJob.Location;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<InterviewQuestion?> AddQuestionAsync(int jobId, InterviewQuestion newQuestion)
    {
        var job = await _db.JobApplications.FindAsync(jobId);
        if (job == null)
            return null;

        newQuestion.JobApplicationId = jobId;
        _db.InterviewQuestions.Add(newQuestion);
        await _db.SaveChangesAsync();

        return newQuestion;
    }

    public async Task<bool> UpdateQuestionAsync(int questionId, InterviewQuestion updatedQuestion)
    {
        var existing = await _db.InterviewQuestions.FindAsync(questionId);
        if (existing == null)
            return false;

        existing.Question = updatedQuestion.Question;
        existing.MyAnswer = updatedQuestion.MyAnswer;
        existing.Rating = updatedQuestion.Rating;
        existing.Notes = updatedQuestion.Notes;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteQuestionAsync(int questionId)
    {
        var question = await _db.InterviewQuestions.FindAsync(questionId);
        if (question == null)
            return false;

        _db.InterviewQuestions.Remove(question);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var job = await _db.JobApplications.FindAsync(id);
        if (job == null)
            return false;

        _db.JobApplications.Remove(job);
        await _db.SaveChangesAsync();
        return true;
    }
}
