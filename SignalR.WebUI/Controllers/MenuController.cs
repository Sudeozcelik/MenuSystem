using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.EntityLayer.Entities;
using System.Linq;

namespace SignalR.WebUI.Controllers
{
    public class MenuController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

       
        public MenuController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult Index(int id)
        {
           
            ViewBag.v = id;

           
            var categories = _categoryService.TGetListAll();
            ViewBag.Categories = categories;

            var values = _productService.TGetListAll();
            return View(values);
        }

        [HttpPost]
        public IActionResult AddBasket(int id)
        {
            
            return RedirectToAction("Index");
        }

        
        public IActionResult About()
        {
            return View();
        }

        
        public IActionResult Contact()
        {
            return View();
        }
    }
}