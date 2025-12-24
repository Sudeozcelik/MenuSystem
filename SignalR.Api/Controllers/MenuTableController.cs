using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.EntityLayer.Entities;

namespace SignalR.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuTableController : ControllerBase
    {
        private readonly IMenuTableService _menuTableService;

        public MenuTableController(IMenuTableService menuTableService)
        {
            _menuTableService = menuTableService;
        }

        [HttpGet]
        public IActionResult MenuTableList()
        {
            var values = _menuTableService.TGetListAll();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateMenuTable(MenuTable menuTable)
        {
            menuTable.Status = false;
            _menuTableService.TAdd(menuTable);
            return Ok("Masa Başarılı Bir Şekilde Eklendi");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMenuTable(int id)
        {
            var value = _menuTableService.TGetByID(id);
            _menuTableService.TDelete(value);
            return Ok("Masa Silindi");
        }

        [HttpPut]
        public IActionResult UpdateMenuTable(MenuTable menuTable)
        {
            _menuTableService.TUpdate(menuTable);
            return Ok("Masa Güncellendi");
        }

        [HttpGet("{id}")]
        public IActionResult GetMenuTable(int id)
        {
            var value = _menuTableService.TGetByID(id);
            return Ok(value);
        }

        // --- İŞTE EKSİK OLAN VE HATAYA SEBEP OLAN METOT ---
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