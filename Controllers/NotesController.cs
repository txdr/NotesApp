using CapNotesApp.Data;
using CapNotesApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CapNotesApp.Controllers
{

    [Authorize]
    public class NotesController : Controller
    {

        private readonly NotesData _data;
        private readonly IWebHostEnvironment _env;

        public NotesController(NotesData data, IWebHostEnvironment env)
        {
            _data = data;
            _env = env;
        }

        public IActionResult Index()
        {
            var notes = _data.Notes
                .Where(n => n.Username == User.Identity!.Name)
                .OrderByDescending(n => n.CreatedUTC)
                .ToList();
            return View(notes);
        }

        // Returns a view with a new empty note model.
        public IActionResult Create() => View("Form", new NoteModel());

        // Creates and submits a NoteModel to the JSON database.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(NoteModel model)
        {
            CheckImage(model);
            if (!ModelState.IsValid) return View("Form", model);

            _data.Notes.Add(new NoteModel
            {
                Id = _data.NextNoteId++,
                Username = User.Identity!.Name!,
                Title = model.Title,
                Content = model.Content,
                ImageUrl = SaveImage(model.Image),
                CreatedUTC = DateTime.UtcNow
            });
            _data.Save();
            return RedirectToAction("Index");
        }

        // Finds the old note, and creates a new view with that note to be edited.
        public IActionResult Edit(int id)
        {
            var note = _data.Notes.FirstOrDefault(n => n.Id == id && n.Username == User.Identity!.Name);
            if (note == null) return NotFound();

            return View("Form", new NoteModel { Id = note.Id, Title = note.Title, Content = note.Content });
        }

        // Finds the old note in the database and changes it's contents to the contents of the edited note.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, NoteModel model)
        {
            var note = _data.Notes.FirstOrDefault(n => n.Id == id && n.Username == User.Identity!.Name);
            if (note == null) return NotFound();

            CheckImage(model);
            if (!ModelState.IsValid) return View("Form", model);

            note.Title = model.Title;
            note.Content = model.Content;
            if (model.Image != null) note.ImageUrl = SaveImage(model.Image);
            _data.Save();
            return RedirectToAction("Index");
        }

        // Deletes a note by id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var note = _data.Notes.FirstOrDefault(n => n.Id == id && n.Username == User.Identity!.Name);
            if (note != null)
            {
                _data.Notes.Remove(note);
                _data.Save();
            }
            return RedirectToAction("Index");
        }

        // Makes sure a image has a .jpg or .png extension, and also makes sure it is less than 2MB.
        private void CheckImage(NoteModel model)
        {
            if (model.Image == null) return;

            var ext = Path.GetExtension(model.Image.FileName).ToLower();
            if (ext != ".jpg" && ext != ".png")
                ModelState.AddModelError("Image", "Only .jpg and .png files are allowed.");
            if (model.Image.Length > 2 * 1024 * 1024)
                ModelState.AddModelError("Image", "Image must be under 2 MB.");
        }

        // Saves the image to wwwroot/uploads and returns its URL ("" if there is no image).
        private string SaveImage(IFormFile? image)
        {
            if (image == null) return "";

            var folder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName).ToLower();
            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            image.CopyTo(stream);
            return "/uploads/" + fileName;
        }

    }
}
