using Microsoft.AspNetCore.Mvc;
using SkillTrackPro.Services;
using System.Threading.Tasks;

namespace SkillTrackPro.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsApiController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsApiController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("export/pdf")]
        public async Task<IActionResult> ExportSkillsReport()
        {
            var fileBytes = await _reportService.GeneratePdfReportAsync();
            return File(fileBytes, "application/pdf", "SkillsReport.pdf");
        }
    }
}
