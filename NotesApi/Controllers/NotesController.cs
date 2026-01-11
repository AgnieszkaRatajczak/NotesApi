using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;

namespace NotesApi.Controllers;

[ApiController]
[Route("notes")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotesController(AppDbContext db)
    {
        _db = db;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IEnumerable<object>> Get()
    {
        return await _db.Notes
            .Where(n => n.UserId == UserId)
            .Select(n => new { n.Id, n.Content })
            .ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Create(NoteDto dto)
    {
        var note = new Note
        {
            Content = dto.Content,
            UserId = UserId
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        return Ok(new { note.Id, note.Content });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, NoteDto dto)
    {
        var note = await _db.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == UserId);

        if (note == null) return NotFound();

        note.Content = dto.Content;
        await _db.SaveChangesAsync();

        return Ok(new { note.Id, note.Content });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _db.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == UserId);

        if (note == null) return NotFound();

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();

        return Ok();
    }
}
