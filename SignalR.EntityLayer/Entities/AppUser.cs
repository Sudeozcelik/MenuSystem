using Microsoft.AspNetCore.Identity;

namespace SignalR.EntityLayer.Entities
{
    public class AppUser : IdentityUser<int> // ID'si sayı (int) olsun
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}