using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EmlakPortali.Hubs
{
    [Authorize(Roles = "Admin,Danisman")]
    public class GeneralHub : Hub
    {
        public GeneralHub()
        {
        }
    }
}
