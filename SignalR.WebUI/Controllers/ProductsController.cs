using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.ProductDto;
using SignalR.EntityLayer.Entities;

namespace SignalR.WebUI.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _webHostEnvironment; // Resim yükleme için şart

        public ProductsController(IProductService productService, ICategoryService categoryService, IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. LİSTELEME SAYFASI
        public IActionResult Index()
        {
            // API çağırmak yerine direkt servisten çekiyoruz (Daha hızlı)
            var values = _productService.TGetListAll();
            return View(values);
        }

        // 2. YENİ ÜRÜN EKLEME SAYFASI (GET)
        [HttpGet]
        public IActionResult CreateProduct()
        {
            LoadCategories(); // Dropdown doldur
            return View();
        }

       
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto, IFormFile ImageUrl)
        {
           
            if (ImageUrl != null)
            {
                var resource = Directory.GetCurrentDirectory();
                var extension = Path.GetExtension(ImageUrl.FileName);
                var imageName = Guid.NewGuid() + extension;
                var saveLocation = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", imageName);

                using (var stream = new FileStream(saveLocation, FileMode.Create))
                {
                    await ImageUrl.CopyToAsync(stream);
                }

                createProductDto.ImageUrl = "/images/" + imageName;
            }
            else
            {
                createProductDto.ImageUrl = "/images/default_burger.jpg"; 
            }

            Product product = new Product()
            {
                ProductName = createProductDto.ProductName,
                Price = createProductDto.Price,
                Description = createProductDto.Description,
                ProductStatus = true,
                ImageUrl = createProductDto.ImageUrl,
                CategoryID = createProductDto.CategoryID 
            };

            _productService.TAdd(product);
            return RedirectToAction("Index");
        }

        // 4. SİLME İŞLEMİ
        public IActionResult DeleteProduct(int id)
        {
            var value = _productService.TGetByID(id);
            _productService.TDelete(value);
            return RedirectToAction("Index");
        }

        // 5. GÜNCELLEME SAYFASI (GET)
        [HttpGet]
        public IActionResult UpdateProduct(int id)
        {
            LoadCategories(); // Dropdown doldur

            var value = _productService.TGetByID(id);

          
            UpdateProductDto updateDto = new UpdateProductDto()
            {
                ProductID = value.ProductID,
                ProductName = value.ProductName,
                Price = value.Price,
                Description = value.Description,
                ImageUrl = value.ImageUrl,
                CategoryID = value.CategoryID,
                ProductStatus = value.ProductStatus
            };

            return View(updateDto);
        }

        // 6. GÜNCELLEME KAYDETME (POST)
        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto, IFormFile ImageUrl)
        {
            
            var existingProduct = _productService.TGetByID(updateProductDto.ProductID);

            
            if (ImageUrl != null)
            {
                var resource = Directory.GetCurrentDirectory();
                var extension = Path.GetExtension(ImageUrl.FileName);
                var imageName = Guid.NewGuid() + extension;
                var saveLocation = Path.Combine(resource, "wwwroot/images", imageName);

                using (var stream = new FileStream(saveLocation, FileMode.Create))
                {
                    await ImageUrl.CopyToAsync(stream);
                }
                updateProductDto.ImageUrl = "/images/" + imageName;
            }
            else
            {
               
                updateProductDto.ImageUrl = existingProduct.ImageUrl;
            }

            // Güncelleme işlemi
            existingProduct.ProductName = updateProductDto.ProductName;
            existingProduct.Price = updateProductDto.Price;
            existingProduct.Description = updateProductDto.Description;
            existingProduct.CategoryID = updateProductDto.CategoryID;
            existingProduct.ImageUrl = updateProductDto.ImageUrl;
            existingProduct.ProductStatus = updateProductDto.ProductStatus;

            _productService.TUpdate(existingProduct);
            return RedirectToAction("Index");
        }

        // YARDIMCI METOT: Kategorileri Dropdown İçin Hazırla
        private void LoadCategories()
        {
            var values = _categoryService.TGetListAll();
            List<SelectListItem> categoryValues = (from x in values
                                                   select new SelectListItem
                                                   {
                                                       Text = x.CategoryName,
                                                       Value = x.CategoryID.ToString()
                                                   }).ToList();
            ViewBag.v = categoryValues;
        }
    }
}