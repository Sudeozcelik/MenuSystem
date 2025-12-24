using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace SignalR.WebUI.Hubs
{
    public class SignalRHub : Hub
    {
       
        public async Task SendCategoryCount()
        {
           
            await Clients.All.SendAsync("ReceiveCategoryCount", "Veri");
        }
    }
}