using SignalR.BusinessLayer.Abstract;
using SignalR.DataAccessLayer.Abstract;
using SignalR.EntityLayer.Entities;
using System.Collections.Generic;

namespace SignalR.BusinessLayer.Concrete
{
    public class BasketManager : IBasketService
    {
        private readonly IBasketDal _basketDal;
        // Sınıfın içine bu metodu ekle:
        public List<Basket> TGetBasketByMenuTableNumber(int id)
        {
            return _basketDal.GetBasketByMenuTableNumber(id);
        }
        public BasketManager(IBasketDal basketDal)
        {
            _basketDal = basketDal;
        }

        public void TAdd(Basket t)
        {
            _basketDal.Insert(t);
        }

        public void TDelete(Basket t)
        {
            _basketDal.Delete(t);
        }

        public void TUpdate(Basket t)
        {
            _basketDal.Update(t);
        }

        public Basket TGetByID(int id)
        {
            return _basketDal.GetByID(id);
        }

        public List<Basket> TGetListAll()
        {
            return _basketDal.GetListAll();
        }
    }
}