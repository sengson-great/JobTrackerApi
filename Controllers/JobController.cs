using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobTrackerApi.Data;
using JobTrackerApi.Models;

namespace JobTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobController : ControllerBase
{
    private readonly AppDbContext _db;
    public JobController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<JobApplication>>> GetAll()
    {
        var jobs = await _db.JobApplications.Include(j => j.InterviewQuestions).OrderByDescending(j => j.DateApplied).ToListAsync();
        return Ok(jobs);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<JobApplication>>> GetByStatus(string status)
    {
        var jobs = await _db.JobApplications.Include(j => j.InterviewQuestions).Where(j => j.Status == status).OrderByDescending(j => j.DateApplied).ToListAsync();
        return Ok(jobs);
    }

    [HttpGet("needs-followup")]
    public async Task<ActionResult<List<JobApplication>>> GetNeedsFollowup()
    {
        var today = DateTime.UtcNow.Date;
        var jobs = await _db.JobApplications
            .Where(j => j.FollowUpDate.HasValue && j.FollowUpDate.Value.Date <= today)
            .Where(j => j.Status != "Rejected" && j.Status != "Accepted")
            .ToListAsync();
        return Ok(jobs);
    }

    [HttpGet("stats")]
    public async Task<ActionResult> GetStats()
    {
        var all = await _db.JobApplications.ToListAsync();

            var stats = new
        {
            Total = all.Count,
            ByStatus = all.GroupBy(j => j.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList(),
            InterviewRate = all.Count > 0 ? 
                (double)all.Count(j => j.Status == "Interviewing" || j.Status == "Technical") / all.Count * 100 : 0,
            OfferRate = all.Count > 0 ?
                (double)all.Count(j => j.Status == "Offer") / all.Count * 100 : 0,
            ResponseRate = all.Count > 0 ?
                (double)all.Count(j => j.Status != "Applied") / all.Count * 100 : 0,
            AverageSalary = all.Where(j => j.SalaryOffer.HasValue).Average(j => j.SalaryOffer)
        };

        return Ok(stats);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobApplication>> GetById(int id)
    {
        var job = await _db.JobApplications
            .Include(j => j.InterviewQuestions)
            .FirstOrDefaultAsync(j => j.Id == id);
            
        if (job == null)
            return NotFound();

        return Ok(job);
    }

    [HttpPost]
    public async Task<ActionResult<JobApplication>> Create(JobApplication newJob)
    {
        newJob.Id = 0;
        newJob.DateApplied = DateTime.UtcNow;

        _db.JobApplications.Add(newJob);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = newJob.Id }, newJob);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<JobApplication>> Update(int id, JobApplication updatedJob)
    {
        if (id != updatedJob.Id)
            return BadRequest();

        var existing = await _db.JobApplications.FindAsync(id);

        if (existing == null)
            return NotFound();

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

        return NoContent();
    }

    [HttpPost("{id}/questions")]
    public async Task<ActionResult<InterviewQuestion>> AddQuestion(int id, InterviewQuestion newQuestion)
    {
        var job = await _db.JobApplications.FindAsync(id);
        if (job == null)
            return NotFound();

        newQuestion.JobApplicationId = id;
        _db.InterviewQuestions.Add(newQuestion);
        await _db.SaveChangesAsync();

        return Ok(newQuestion);
    }

    [HttpPut("questions/{questionId}")]
    public async Task<ActionResult> UpdateQuestion(int questionId, InterviewQuestion updatedQuestion)
    {
        var existing = await _db.InterviewQuestions.FindAsync(questionId);
        if (existing == null)
            return NotFound();

        existing.Question = updatedQuestion.Question;
        existing.MyAnswer = updatedQuestion.MyAnswer;
        existing.Rating = updatedQuestion.Rating;
        existing.Notes = updatedQuestion.Notes;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("questions/{questionId}")]
    public async Task<ActionResult> DeleteQuestion(int questionId)
    {
        var question = await _db.InterviewQuestions.FindAsync(questionId);
        if (question == null)
            return NotFound();

        _db.InterviewQuestions.Remove(question);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var job = await _db.JobApplications.FindAsync(id);
        if (job == null)
            return NotFound();

        _db.JobApplications.Remove(job);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}