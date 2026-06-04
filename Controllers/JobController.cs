using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using JobTrackerApi.Models;
using JobTrackerApi.Services;

namespace JobTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<ActionResult<List<JobApplication>>> GetAll()
    {
        var jobs = await _jobService.GetAllAsync();
        return Ok(jobs);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<JobApplication>>> GetByStatus(string status)
    {
        var jobs = await _jobService.GetByStatusAsync(status);
        return Ok(jobs);
    }

    [HttpGet("needs-followup")]
    public async Task<ActionResult<List<JobApplication>>> GetNeedsFollowup()
    {
        var jobs = await _jobService.GetNeedsFollowupAsync();
        return Ok(jobs);
    }

    [HttpGet("stats")]
    public async Task<ActionResult<JobStats>> GetStats()
    {
        var stats = await _jobService.GetStatsAsync();
        return Ok(stats);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobApplication>> GetById(int id)
    {
        var job = await _jobService.GetByIdAsync(id);
        if (job == null)
            return NotFound();

        return Ok(job);
    }

    [HttpPost]
    public async Task<ActionResult<JobApplication>> Create(JobApplication newJob)
    {
        var created = await _jobService.CreateAsync(newJob);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<JobApplication>> Update(int id, JobApplication updatedJob)
    {
        if (id != updatedJob.Id)
            return BadRequest();

        var updated = await _jobService.UpdateAsync(id, updatedJob);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id}/questions")]
    public async Task<ActionResult<InterviewQuestion>> AddQuestion(int id, InterviewQuestion newQuestion)
    {
        var question = await _jobService.AddQuestionAsync(id, newQuestion);
        if (question == null)
            return NotFound();

        return Ok(question);
    }

    [HttpPut("questions/{questionId}")]
    public async Task<ActionResult> UpdateQuestion(int questionId, InterviewQuestion updatedQuestion)
    {
        var updated = await _jobService.UpdateQuestionAsync(questionId, updatedQuestion);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("questions/{questionId}")]
    public async Task<ActionResult> DeleteQuestion(int questionId)
    {
        var deleted = await _jobService.DeleteQuestionAsync(questionId);
        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _jobService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}