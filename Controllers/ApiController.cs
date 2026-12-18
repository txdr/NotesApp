using CapNotesApp.Data;
using CapNotesApp.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CapNotesApp.Controllers
{

    [ApiController]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class ApiController : ControllerBase
    {

        private readonly NotesData _data;

        public ApiController(NotesData data) => _data = data;

        [AllowAnonymous]
        [HttpGet("/health")]
        public IActionResult Health() => Ok(new { status = "ok" });

        [HttpGet("/api/notes")]
        public IActionResult GetNotes()
        {
            var notes = _data.Notes
                .Where(n => n.Username == User.Identity!.Name)
                .OrderByDescending(n => n.CreatedUTC)
                .ToList();
            return Ok(notes);
        }

        [HttpGet("/api/notes/{id}")]
        public IActionResult GetNote(int id)
        {
            var note = _data.Notes.FirstOrDefault(n => n.Id == id && n.Username == User.Identity!.Name);
            if (note == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(note);
            }
        }

        [HttpPost("/api/notes")]
        public IActionResult CreateNote(NoteModel note)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            note.Id = _data.NextNoteId++;
            note.Username = User.Identity!.Name!;
            note.ImageUrl = "";
            note.CreatedUTC = DateTime.UtcNow;
            _data.Notes.Add(note);
            _data.Save();
            return CreatedAtAction(nameof(GetNote), new { id = note.Id }, note);
        }

        [HttpDelete("/api/notes/{id}")]
        public IActionResult DeleteNote(int id)
        {
            var note = _data.Notes.FirstOrDefault(n => n.Id == id && n.Username == User.Identity!.Name);
            if (note == null)
            {
                return NotFound();
            }
            _data.Notes.Remove(note);
            _data.Save();
            return NoContent();
        }

    }
}
