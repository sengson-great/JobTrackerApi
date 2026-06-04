using System.Collections.Generic;
using System.Threading.Tasks;
using JobTrackerApi.Models;

namespace JobTrackerApi.Services;

public interface IJobService
{
    Task<List<JobApplication>> GetAllAsync();
    Task<List<JobApplication>> GetByStatusAsync(string status);
    Task<List<JobApplication>> GetNeedsFollowupAsync();
    Task<JobStats> GetStatsAsync();
    Task<JobApplication?> GetByIdAsync(int id);
    Task<JobApplication> CreateAsync(JobApplication newJob);
    Task<bool> UpdateAsync(int id, JobApplication updatedJob);
    Task<InterviewQuestion?> AddQuestionAsync(int jobId, InterviewQuestion newQuestion);
    Task<bool> UpdateQuestionAsync(int questionId, InterviewQuestion updatedQuestion);
    Task<bool> DeleteQuestionAsync(int questionId);
    Task<bool> DeleteAsync(int id);
}
