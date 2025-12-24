using System.Collections.Generic;
using System.Text.Json.Serialization; // Bunu unutma

namespace SignalR.EntityLayer.Entities
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public bool Status { get; set; }
        [JsonIgnore]
        public List<Product>? Products { get; set; }
    }
}