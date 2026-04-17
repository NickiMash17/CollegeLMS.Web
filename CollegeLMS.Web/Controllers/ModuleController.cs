using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CollegeLMS.Web.Data;
using CollegeLMS.Web.Models;

namespace CollegeLMS.Web.Controllers
{
    public class ModuleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ModuleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Module
        public async Task<IActionResult> Index()
        {
            var modules = _context.Modules
                .Include(m => m.Course)
                .Include(m => m.Lecturer)
                .Include(m => m.Student);
            return View(await modules.AsNoTracking().ToListAsync());
        }

        // GET: Module/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var module = await _context.Modules
                .Include(m => m.Course)
                .Include(m => m.Lecturer)
                .Include(m => m.Student)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            return module == null ? NotFound() : View(module);
        }

        // GET: Module/Create
        public IActionResult Create()
        {
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseName");
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "LastName");
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "LastName");
            return View();
        }

        // POST: Module/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ModuleID,ModuleName,Credits,CourseId,LecturerId,StudentId")] Module module)
        {
            if (ModelState.IsValid)
            {
                _context.Add(module);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseName", module.CourseId);
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "LastName", module.LecturerId);
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "LastName", module.StudentId);
            return View(module);
        }

        // GET: Module/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var module = await _context.Modules.FindAsync(id);
            if (module == null) return NotFound();

            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseName", module.CourseId);
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "LastName", module.LecturerId);
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "LastName", module.StudentId);
            return View(module);
        }

        // POST: Module/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ModuleID,ModuleName,Credits,CourseId,LecturerId,StudentId")] Module module)
        {
            if (id != module.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseName", module.CourseId);
                ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "LastName", module.LecturerId);
                ViewData["StudentId"] = new SelectList(_context.Students, "Id", "LastName", module.StudentId);
                return View(module);
            }

            try
            {
                _context.Update(module);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Modules.AnyAsync(e => e.Id == module.Id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Module/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var module = await _context.Modules
                .Include(m => m.Course)
                .Include(m => m.Lecturer)
                .Include(m => m.Student)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            return module == null ? NotFound() : View(module);
        }

        // POST: Module/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module != null)
            {
                _context.Modules.Remove(module);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
