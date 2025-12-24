using SignalR.BusinessLayer.Abstract;
using SignalR.DataAccessLayer.Abstract;
using SignalR.EntityLayer.Entities;
using System.Collections.Generic;

namespace SignalR.BusinessLayer.Concrete
{
    public class BookingManager : IBookingService
    {
        private readonly IBookingDal _bookingDal;

        public BookingManager(IBookingDal bookingDal)
        {
            _bookingDal = bookingDal;
        }

        public void TAdd(Booking t)
        {
            if (string.IsNullOrEmpty(t.Mail))
            {
                t.Mail = "Belirtilmedi";
            }
            _bookingDal.Insert(t);
        }

        public void TDelete(Booking t)
        {
            _bookingDal.Delete(t);
        }

        public void TUpdate(Booking t)
        {
            if (string.IsNullOrEmpty(t.Mail))
            {
                t.Mail = "Belirtilmedi";
            }
            _bookingDal.Update(t);
        }

        public Booking TGetByID(int id)
        {
            return _bookingDal.GetByID(id);
        }

        public List<Booking> TGetListAll()
        {
            return _bookingDal.GetListAll();
        }
    }
}