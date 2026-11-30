using JobTracker.Api.Data;
using JobTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobApplicationsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<JobApplication>>> GetAll()
        => await db.JobApplications.OrderByDescending(j => j.AppliedDate).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<JobApplication>> GetById(int id)
    {
        var item = await db.JobApplications.FindAsync(id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<JobApplication>> Create(JobApplication item)
    {
        db.JobApplications.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, JobApplication item)
    {
        if (id != item.Id) return BadRequest();
        if (!await db.JobApplications.AnyAsync(j => j.Id == id)) return NotFound();

        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.JobApplications.FindAsync(id);
        if (item is null) return NotFound();

        db.JobApplications.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}