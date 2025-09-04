using SkillTrackPro.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkillTrackPro.Services
{
    public interface IReportService
    {
        Task<byte[]> GeneratePdfReportAsync();
        Task<Dictionary<string, int>> GetSkillCountsByLevelAsync();
        Task<double> GetAverageProgressAsync();
        Task<IEnumerable<Skill>> GetAllSkillsAsync();
        Task<string?> GetSkillsReportDataAsync(); 
    }
}
