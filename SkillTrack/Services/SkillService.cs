using SkillTrackPro.Models;
using SkillTrackPro.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace SkillTrackPro.Services
{
    public class SkillService : ISkillService
    {
        private readonly ApplicationDbContext _context;


        public SkillService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Skill>> GetAllSkillsAsync()
        {
            return await _context.Skills.ToListAsync();
        }


        public async Task<Skill?> GetSkillByIdAsync(int id)
        {
            return await _context.Skills.FindAsync(id);
        }


        public async Task AddSkillAsync(Skill skill)
        {
            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();
        }


        public async Task<bool> UpdateSkillAsync(Skill skill)
        {
            var exists = await _context.Skills.AnyAsync(s => s.Id == skill.Id);
            if (!exists) return false;


            _context.Skills.Update(skill);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeleteSkillAsync(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill == null) return false;


            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}