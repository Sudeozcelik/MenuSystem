namespace SignalR.EntityLayer.Entities
{
    public class About // Başına 'public' ekledik!
    {
        public int AboutID { get; set; }
        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}