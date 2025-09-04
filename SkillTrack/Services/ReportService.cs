using Microsoft.EntityFrameworkCore;
using SkillTrackPro.Data;
using SkillTrackPro.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillTrackPro.Services
{
    public class ReportService(ApplicationDbContext context, PdfService pdfService) : IReportService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly PdfService _pdfService = pdfService;

        
        public async Task<byte[]> GeneratePdfReportAsync()
        {
            var skills = await _context.Skills.ToListAsync();
            return _pdfService.GenerateSkillReport(skills);
        }

        
        public async Task<Dictionary<string, int>> GetSkillCountsByLevelAsync()
        {
            return await _context.Skills
                .GroupBy(s => s.Level)
                .Select(g => new { Level = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Level, x => x.Count);
        }

        // ✅ Calculate average progress
        public async Task<double> GetAverageProgressAsync()
        {
            if (!await _context.Skills.AnyAsync())
                return 0;

            return await _context.Skills.AverageAsync(s => s.Progress);
        }

        // ✅ Return all skills
        public async Task<IEnumerable<Skill>> GetAllSkillsAsync()
        {
            return await _context.Skills.ToListAsync();
        }

        // ✅ Fixed implementation
        public async Task<string?> GetSkillsReportDataAsync()
        {
            var skills = await _context.Skills.ToListAsync();

            if (skills.Count == 0)
                return "No skills available in the database.";

            var avgProgress = skills.Average(s => s.Progress);

            var groupedByLevel = skills
                .GroupBy(s => s.Level)
                .Select(g => $"{g.Key}: {g.Count()} skills")
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine("Skill Report Summary");
            sb.AppendLine("-------------------");
            sb.AppendLine($"Total Skills: {skills.Count}");
            sb.AppendLine($"Average Progress: {avgProgress:F2}%");
            sb.AppendLine("Skills by Level:");
            foreach (var line in groupedByLevel)
            {
                sb.AppendLine($" - {line}");
            }

            return sb.ToString();
        }
    }
}
