using SignalR.EntityLayer.Entities;
using System.Collections.Generic;

namespace SignalR.DataAccessLayer.Abstract
{
    public interface IProductDal : IGenericDal<Product>
    {
        // Özel metot: Ürünleri kategorileriyle beraber getir
        List<Product> GetProductsWithCategories();
    }
}