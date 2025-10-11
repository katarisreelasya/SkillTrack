using Microsoft.AspNetCore.Mvc;
using SkillTrackPro.Data;
using SkillTrackPro.Models;
using System.Linq;

namespace SkillTrack.Controllers
{
    public class UserProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var profiles = _context.UserProfiles.ToList();
            return View(profiles);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(UserProfile profile)
        {
            if (ModelState.IsValid)
            {
                _context.UserProfiles.Add(profile);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(profile);
        }

        public IActionResult Edit(int id)
        {
            var profile = _context.UserProfiles.Find(id);
            if (profile == null)
            {
                return NotFound();
            }
            return View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UserProfile profile)
        {
            if (ModelState.IsValid)
            {
                _context.UserProfiles.Update(profile);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(profile);
        }

        public IActionResult Delete(int id)
        {
            var profile = _context.UserProfiles.Find(id);
            if (profile == null)
            {
                return NotFound();
            }
            return View(profile);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var profile = _context.UserProfiles.Find(id);
            if (profile == null)
            {
                return NotFound();
            }
            _context.UserProfiles.Remove(profile);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
