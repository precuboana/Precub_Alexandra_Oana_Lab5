using Microsoft.AspNetCore.Mvc;
using Precub_Alexandra_Oana_Lab5.Models;
using Precub_Alexandra_Oana_Lab5.Services;
using System.Threading.Tasks;
namespace Precub_Alexandra_Oana_Lab5.Controllers
{
    //public class RiskPredictionController : Controller
    //{

    //    private readonly IRiskPredictionService _riskService;
    //    public RiskPredictionController(IRiskPredictionService riskService)
    //    {
    //        _riskService = riskService;
    //    }
    //    // GET: /RiskPrediction/Index
    //    [HttpGet]
    //    public IActionResult Index()
    //    {

    //        var model = new RiskPredictionViewModel();
    //        return View(model);
    //    }
    //    // POST: /RiskPrediction/Index
    //    [HttpPost]
    //    public async Task<IActionResult> Index(RiskPredictionViewModel model)
    //    {
    //        if (!ModelState.IsValid)
    //        {
    //            return View(model);
    //        }
    //        var input = new RiskInput
    //        {
    //            InspectionType = model.InspectionType,
    //            ViolationDescription = model.ViolationDescription
    //        };
    //        // apelăm Web API-ul
    //        var prediction = await _riskService.PredictRiskAsync(input);
    //        model.PredictedRisk = prediction;
    //        return View(model);
    //    }
    //}
    public class RiskPredictionController : Controller
    {
        private readonly IRiskPredictionService _riskService;
        public RiskPredictionController(IRiskPredictionService riskService)
        {
            _riskService = riskService;
        }
        // GET: /RiskPrediction/Index
        [HttpGet]
        public IActionResult Index()
        {

            var model = new RiskPredictionViewModel();
            return View(model);
        }
        // POST: /RiskPrediction/Index
        [HttpPost]
        public async Task<IActionResult> Index(RiskPredictionViewModel model)
        {
            // 1. verificare validarea formularului
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Formularul nu este valid. Verifică câmpurile.";
                return View(model);
            }

            try
            {
                var input = new RiskInput
                {
                    InspectionType = model.InspectionType,
                    ViolationDescription = model.ViolationDescription
                };

                // 2. incercare apel
                var prediction = await _riskService.PredictRiskAsync(input);

                // 3. verific daca serviciul a intors un mesaj de eroare (cel cu DEBUG sau ERROR)
                if (prediction != null && (prediction.StartsWith("DEBUG") || prediction.StartsWith("ERROR")))
                {
                    ViewBag.Error = prediction;
                }
                else
                {
                    model.PredictedRisk = prediction;
                }
            }
            catch (Exception ex)
            {
                // 4. prindem erorile de conexiune (ex: API/ssl/port)
                ViewBag.Error = $"CRITICAL EXCEPTION: {ex.Message}";
                if (ex.InnerException != null)
                {
                    ViewBag.Error += $" || INTERNAL: {ex.InnerException.Message}";
                }
            }

            return View(model);
        }
    }
}
