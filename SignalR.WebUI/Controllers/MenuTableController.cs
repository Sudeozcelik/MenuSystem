using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;

namespace SignalR.WebUI.Controllers
{
    public class MenuTableController : Controller
    {
        private readonly IMenuTableService _menuTableService;

        public MenuTableController(IMenuTableService menuTableService)
        {
            _menuTableService = menuTableService;
        }

        [HttpGet]
        public IActionResult TableListByStatus()
        {
            return View();
        }
        [HttpGet("ChangeMenuTableStatusToFalse/{id}")]
        public IActionResult ChangeMenuTableStatusToFalse(int id)
        {
            var value = _menuTableService.TGetByID(id);
            value.Status = false; // Durumu BOŞ (false) yap
            _menuTableService.TUpdate(value);
            return Ok("Masa Durumu Boş Olarak Güncellendi");
        }
    }
}