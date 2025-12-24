using Microsoft.AspNetCore.Mvc;

namespace SignalR.WebUI.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}