using HotWorkPermitWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace HotWorkPermitWeb.Controllers
{
    public class HotWorkPermitController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public HotWorkPermitController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new HotWorkPermitModel();

            // Prepopulate checklist items
            model.ChecklistItems = new List<string>
            {
                "Fire extinguisher available at site",
                "Work area cleared of combustible materials",
                "Fire watch assigned during work",
                "Proper PPE provided and in use",
                "Ventilation adequate"
            };

            model.CommissionedChecklistItems = new List<string>
            {
                "Equipment isolated from live systems",
                "Lockout/Tagout applied",
                "Confined space entry permit checked",
                "Continuous gas monitoring arranged",
                "Emergency escape route clear"
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult GeneratePDF(HotWorkPermitModel model)
        {
            // Repopulate checklist items (to keep them consistent on POST)
            model.ChecklistItems = new List<string>
            {
                "Fire extinguisher available at site",
                "Work area cleared of combustible materials",
                "Fire watch assigned during work",
                "Proper PPE provided and in use",
                "Ventilation adequate"
            };

            model.CommissionedChecklistItems = new List<string>
            {
                "Equipment isolated from live systems",
                "Lockout/Tagout applied",
                "Confined space entry permit checked",
                "Continuous gas monitoring arranged",
                "Emergency escape route clear"
            };

            // Resolve path for the black circle image
            string circlePath = Path.Combine(_env.WebRootPath, "Content", "black_circle.png");

            // Generate PDF
            byte[] pdfBytes = PdfGenerator.CreateHotWorkPermitPdf(model, circlePath);

            return File(pdfBytes, "application/pdf", "HotWorkPermit.pdf");
        }
    }
}
