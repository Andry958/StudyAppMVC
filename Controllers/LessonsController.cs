using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudyApp.Data.Entities;
using StudyApp.Data;
using Microsoft.EntityFrameworkCore;

public class LessonsController : Controller
{
    private readonly AppDbContext _context;

    public LessonsController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var lessons = _context.Lessons.Include(x => x.Subject).ToList();
        return View(lessons);
    }

    public IActionResult Looking(Guid id)
    {
        var lesson = _context.Lessons
            .Include(l => l.Subject)
            .FirstOrDefault(l => l.Id == id);

        if (lesson == null) return NotFound();

        return View(lesson);
    }

    public IActionResult Details(Guid id)
    {
        var lesson = _context.Lessons.Find(id);
        if (lesson == null) return NotFound();
        return View(lesson);
    }

    public IActionResult Create()
    {
        ViewBag.Subjects = new SelectList(_context.Subjects, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Lesson lesson)
    {
        if(lesson.Title is null || lesson.SubjectId == Guid.Empty || lesson.Title.Length < 3 || !char.IsUpper(lesson.Title[0]))
            {
            ViewBag.Subjects = new SelectList(_context.Subjects, "Id", "Name", lesson.SubjectId);
            if (lesson.Title is null || lesson.Title.Length < 3)
            {
                ModelState.AddModelError("Title", "Title must have at least 3 characters.");
            }
            else if (!char.IsUpper(lesson.Title[0]))
            {
                ModelState.AddModelError("Title", "Title must start with a capital letter.");
            }

            if (lesson.SubjectId == Guid.Empty)
            {
                ModelState.AddModelError("SubjectId", "Please select a subject.");
            }

            return View(lesson);
        }


        lesson.CreatedAt = DateTime.UtcNow;
        _context.Lessons.Add(lesson);
        _context.SaveChanges();
        Console.WriteLine("Lesson created successfully.");
        return RedirectToAction(nameof(Index));


    }

    public IActionResult Edit(Guid id)
    {
        var lesson = _context.Lessons.Find(id);
        if (lesson == null) return NotFound();

        ViewBag.Subjects = new SelectList(_context.Subjects, "Id", "Name", lesson.SubjectId);
        return View(lesson);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Lesson lesson)
    {
        if (lesson.Title is not null)
        {
            lesson.CreatedAt = DateTime.UtcNow;
            _context.Lessons.Update(lesson);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


        ViewBag.Subjects = new SelectList(_context.Subjects, "Id", "Name", lesson.SubjectId);
        return View(lesson);
    }

    public IActionResult Delete(Guid id)
    {
        var lesson = _context.Lessons.Find(id);
        if (lesson == null) return NotFound();
        return View(lesson);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(Guid id)
    {
        var lesson = _context.Lessons.Find(id);
        if (lesson == null) return NotFound();

        _context.Lessons.Remove(lesson);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
