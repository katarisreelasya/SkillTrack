using Microsoft.AspNetCore.Mvc;
using SkillTrackPro.Services;
using System.Threading.Tasks;

namespace SkillTrackPro.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        // ✅ View report in browser
        public async Task<IActionResult> Index()
        {
            var reportData = await _reportService.GetSkillsReportDataAsync();
            return View(model: reportData); // passes string to Razor view
        }

        // ✅ Download PDF report
        public async Task<IActionResult> ExportPdf()
        {
            var fileBytes = await _reportService.GeneratePdfReportAsync();
            return File(fileBytes, "application/pdf", "SkillsReport.pdf");
        }
    }
}
