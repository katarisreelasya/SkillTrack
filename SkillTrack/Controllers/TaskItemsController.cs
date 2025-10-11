using Microsoft.AspNetCore.Mvc;
using SkillTrackPro.Data;
using SkillTrackPro.Models;
using System.Linq;

namespace SkillTrack.Controllers
{
    public class TaskItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TaskItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TaskItem
        public IActionResult Index()
        {
            var tasks = _context.TaskItems.ToList();
            return View(tasks);
        }

        // GET: TaskItem/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TaskItem/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskItems task)
        {
            if (ModelState.IsValid)
            {
                _context.TaskItems.Add(task);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        // GET: TaskItem/Edit/5
        public IActionResult Edit(int id)
        {
            var task = _context.TaskItems.Find(id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }

        // POST: TaskItem/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TaskItems task)
        {
            if (ModelState.IsValid)
            {
                _context.TaskItems.Update(task);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        // GET: TaskItem/Delete/5
        public IActionResult Delete(int id)
        {
            var task = _context.TaskItems.Find(id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }

        // POST: TaskItem/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var task = _context.TaskItems.Find(id);
            if (task == null)
            {
                return NotFound();
            }
            _context.TaskItems.Remove(task);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
