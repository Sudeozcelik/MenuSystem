using SignalR.BusinessLayer.Abstract;
using SignalR.DataAccessLayer.Abstract;
using SignalR.EntityLayer.Entities;
using System.Collections.Generic;

namespace SignalR.BusinessLayer.Concrete
{
    public class NotificationManager : INotificationService
    {
        private readonly INotificationDal _notificationDal;

        public NotificationManager(INotificationDal notificationDal)
        {
            _notificationDal = notificationDal;
        }

        public void TAdd(Notification t) => _notificationDal.Insert(t);
        public void TDelete(Notification t) => _notificationDal.Delete(t);
        public Notification TGetByID(int id) => _notificationDal.GetByID(id);
        public List<Notification> TGetListAll() => _notificationDal.GetListAll();
        public void TUpdate(Notification t) => _notificationDal.Update(t);

        public int TNotificationCountByStatusFalse() => _notificationDal.NotificationCountByStatusFalse();
        public List<Notification> TGetAllNotificationByFalse() => _notificationDal.GetAllNotificationByFalse();
    }
}