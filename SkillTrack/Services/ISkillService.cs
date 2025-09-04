using SkillTrackPro.Models;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace SkillTrackPro.Services
{
    public interface ISkillService
    {
        Task<IEnumerable<Skill>> GetAllSkillsAsync();
        Task<Skill?> GetSkillByIdAsync(int id);
        Task AddSkillAsync(Skill skill);
        Task<bool> UpdateSkillAsync(Skill skill);
        Task<bool> DeleteSkillAsync(int id);
    }
}