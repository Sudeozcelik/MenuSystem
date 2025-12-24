using System.Collections.Generic;

namespace SignalR.BusinessLayer.Abstract
{
    public interface IGenericService<T>
    {
        void TAdd(T t);
        void TDelete(T t);
        void TUpdate(T t);
        List<T> TGetListAll();
        T TGetByID(int id);
    }
}