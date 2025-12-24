using Microsoft.AspNetCore.SignalR;
using SignalR.BusinessLayer.Abstract;

namespace SignalR.Api.Hubs
{
    public class SignalRHub : Hub
    {
        private readonly IMenuTableService _menuTableService;
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly IBookingService _bookingService;
        private readonly INotificationService _notificationService; 

        public SignalRHub(IMenuTableService menuTableService, ICategoryService categoryService, IProductService productService, IBookingService bookingService, INotificationService notificationService)
        {
            _menuTableService = menuTableService;
            _categoryService = categoryService;
            _productService = productService;
            _bookingService = bookingService;
            _notificationService = notificationService;
        }

        // 1. Masa Durumları
        public async Task GetMenuTableStatus()
        {
            var value = _menuTableService.TGetListAll();
            await Clients.All.SendAsync("ReceiveMenuTableStatus", value);
        }

        // 2. Dashboard İstatistikleri
        public async Task SendProgress()
        {
            var totalMenuTableCount = _menuTableService.TGetListAll().Count();
            await Clients.All.SendAsync("ReceiveTotalMenuTableCount", totalMenuTableCount);

            var totalCategoryCount = _categoryService.TGetListAll().Count();
            await Clients.All.SendAsync("ReceiveTotalCategoryCount", totalCategoryCount);

            var totalProductCount = _productService.TGetListAll().Count();
            await Clients.All.SendAsync("ReceiveTotalProductCount", totalProductCount);

            var totalBookingCount = _bookingService.TGetListAll().Count();
            await Clients.All.SendAsync("ReceiveTotalBookingCount", totalBookingCount);

            var averageProductPrice = _productService.TGetListAll().Average(x => x.Price);
            await Clients.All.SendAsync("ReceiveAverageProductPrice", averageProductPrice.ToString("0.00") + " ₺");
        }

        // 3. Bildirim Sistemi (YENİ METOT)
        public async Task SendNotification()
        {
            // Okunmamış bildirim sayısı
            var value = _notificationService.TNotificationCountByStatusFalse();
            await Clients.All.SendAsync("ReceiveNotificationCount", value);

            // Okunmamış bildirim listesi
            var notificationListByFalse = _notificationService.TGetAllNotificationByFalse();
            await Clients.All.SendAsync("ReceiveNotificationList", notificationListByFalse);
        }
    }
}