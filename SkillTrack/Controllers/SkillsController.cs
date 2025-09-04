using Microsoft.AspNetCore.Mvc;
using SkillTrackPro.Models;
using SkillTrackPro.Services;
using System.Threading.Tasks;

namespace SkillTrackPro.Controllers
{
    public class skillsController : Controller
    {
        private readonly ISkillService _skillService;

        public skillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        // GET: /SkillsMvc
        public async Task<IActionResult> Index()
        {
            var skills = await _skillService.GetAllSkillsAsync();
            return View(skills); // Looks for Views/SkillsMvc/Index.cshtml
        }

        // GET: /SkillsMvc/Create
        public IActionResult Create()
        {
            return View(); // Views/SkillsMvc/Create.cshtml
        }

        // POST: /SkillsMvc/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Skill skill)
        {
            if (ModelState.IsValid)
            {
                await _skillService.AddSkillAsync(skill);
                return RedirectToAction(nameof(Index));
            }
            return View(skill);
        }

        // GET: /SkillsMvc/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var skill = await _skillService.GetSkillByIdAsync(id);
            if (skill == null) return NotFound();
            return View(skill); // Views/SkillsMvc/Edit.cshtml
        }

        // POST: /SkillsMvc/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Skill skill)
        {
            if (id != skill.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var updated = await _skillService.UpdateSkillAsync(skill);
                if (!updated) return NotFound();
                return RedirectToAction(nameof(Index));
            }
            return View(skill);
        }

        // GET: /SkillsMvc/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var skill = await _skillService.GetSkillByIdAsync(id);
            if (skill == null) return NotFound();
            return View(skill); 
        }

        // POST: /SkillsMvc/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _skillService.DeleteSkillAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
