namespace SignalR.EntityLayer.Entities
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }

        public int ProductID { get; set; }
        public Product Product { get; set; } // Hangi Ürün?

        public int OrderID { get; set; }
        public Order Order { get; set; } // Hangi Sipariş?

        public int Count { get; set; } // Kaç tane? (Örn: 2 tane Cola)
        public decimal UnitPrice { get; set; } // Birim Fiyatı
        public decimal TotalPrice { get; set; } // Satır Toplamı (Count * UnitPrice)
    }
}