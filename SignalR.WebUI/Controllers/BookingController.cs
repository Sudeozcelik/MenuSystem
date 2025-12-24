using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.EntityLayer.Entities;

namespace SignalR.WebUI.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var values = _bookingService.TGetListAll();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateBooking()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBooking(Booking booking)
        {
            _bookingService.TAdd(booking);
            return RedirectToAction("Index");
        }

        public IActionResult DeleteBooking(int id)
        {
            var value = _bookingService.TGetByID(id);
            _bookingService.TDelete(value);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateBooking(int id)
        {
            var value = _bookingService.TGetByID(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateBooking(Booking booking)
        {
            _bookingService.TUpdate(booking);
            return RedirectToAction("Index");
        }
    }
}