using System;

namespace SignalR.EntityLayer.Entities
{
    public class Contact // Başına 'public' ekledik!
    {
        public int ContactID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; } // Mesajın atıldığı tarih
    }
}