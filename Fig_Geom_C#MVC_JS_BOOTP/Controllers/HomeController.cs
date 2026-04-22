using System.Diagnostics;
using Fig_Geom_C_MVC_JS_BOOTP.Models;
using Microsoft.AspNetCore.Mvc;

namespace Fig_Geom_C_MVC_JS_BOOTP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult Calcola(string tipo, double val1, double val2)
        {
            // Crea la figura corretta in base alla scelta dell'utente
            IFiguraPiana figura = tipo switch
            {
                "Quadrato" => new Quadrato(val1),
                "Rettangolo" => new Rettangolo(val1, val2),
                "Cerchio" => new Cerchio(val1),
                "Pentagono" => new Pentagono(val1),
                _ => null
            };

            // Se la figura è valida, calcola e passa i risultati alla View
            if (figura != null)
            {
                ViewBag.Nome = figura.Nome;
                ViewBag.Perimetro = figura.CalcoloPerimetro();
                ViewBag.Area = figura.CalcoloArea();
            }

            // Ritorna alla View Index con i risultati calcolati
            return View("Index");
        }
    }
}
