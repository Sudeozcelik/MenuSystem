using SignalR.EntityLayer.Entities;

public class Order
{
    public int OrderID { get; set; }
    public int MenuTableID { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string Description { get; set; }
    public bool Status { get; set; }
    public List<OrderDetail> OrderDetails { get; set; }
}