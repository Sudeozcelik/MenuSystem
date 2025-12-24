using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.Abstract
{
    public interface INotificationDal : IGenericDal<Notification>
    {
        int NotificationCountByStatusFalse(); // Okunmamış bildirim sayısı
        List<Notification> GetAllNotificationByFalse(); // Okunmamışları listele
    }
}
