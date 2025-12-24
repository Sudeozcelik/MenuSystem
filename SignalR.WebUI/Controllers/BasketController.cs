using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR; // EKLENDİ
using SignalR.BusinessLayer.Abstract;
using SignalR.EntityLayer.Entities;
using SignalR.WebUI.Hubs; // EKLENDİ
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SignalR.WebUI.Controllers
{
    public class BasketController : Controller
    {
        private readonly IBasketService _basketService;
        private readonly IOrderService _orderService;
        private readonly IOrderDetailService _orderDetailService;
        private readonly IMenuTableService _menuTableService;
        private readonly IProductService _productService;
        private readonly IHubContext<SignalRHub> _hubContext; 

        public BasketController(IBasketService basketService,
                                IOrderService orderService,
                                IOrderDetailService orderDetailService,
                                IMenuTableService menuTableService,
                                IProductService productService,
                                IHubContext<SignalRHub> hubContext) 
        {
            _basketService = basketService;
            _orderService = orderService;
            _orderDetailService = orderDetailService;
            _menuTableService = menuTableService;
            _productService = productService;
            _hubContext = hubContext; 
        }

        [HttpGet]
        public IActionResult Index(int id)
        {
            if (id == 0) return BadRequest("Lütfen QR kodu okutunuz.");
            ViewBag.MasaID = id;
            var values = _basketService.TGetBasketByMenuTableNumber(id);
            return View(values);
        }

        [HttpPost]
        public IActionResult AddBasket(int id, int menuTableId)
        {
            if (menuTableId == 0) return BadRequest("Masa seçili değil");
            var product = _productService.TGetByID(id);

            Basket basket = new Basket();
            basket.ProductID = id;
            basket.MenuTableID = menuTableId;
            basket.Price = product.Price;
            basket.Count = 1;
            basket.TotalPrice = product.Price;

            _basketService.TAdd(basket);
            return Ok();
        }

        public IActionResult DeleteBasket(int id)
        {
            var value = _basketService.TGetByID(id);
            _basketService.TDelete(value);
            return RedirectToAction("Index", new { id = value.MenuTableID });
        }

        [HttpPost]
        public async Task<IActionResult> CompleteOrder(int menuTableId) 
        {
            int masaId = menuTableId;
            var basketItems = _basketService.TGetBasketByMenuTableNumber(masaId);

            if (basketItems.Count > 0)
            {
                Order order = new Order
                {
                    MenuTableID = masaId,
                    OrderDate = DateTime.Now,
                    TotalPrice = basketItems.Sum(x => x.TotalPrice),
                    Description = $"Masa {masaId} Siparişi",
                    Status = true
                };
                _orderService.TAdd(order);

                var table = _menuTableService.TGetByID(masaId);
                if (table != null)
                {
                    table.Status = true;
                    _menuTableService.TUpdate(table);
                }

                foreach (var item in basketItems)
                {
                    OrderDetail orderDetail = new OrderDetail
                    {
                        ProductID = item.ProductID,
                        Count = (int)item.Count,
                        UnitPrice = item.Price,
                        TotalPrice = item.TotalPrice,
                        OrderID = order.OrderID
                    };
                    _orderDetailService.TAdd(orderDetail);
                    _basketService.TDelete(item);
                }

                await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Masa {masaId} yeni sipariş verdi!");
            }

            return RedirectToAction("Index", "Menu", new { id = masaId });
        }
    }
}