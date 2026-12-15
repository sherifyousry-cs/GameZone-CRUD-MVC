using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Server
{
    public interface ICategareServer
    {
        public IEnumerable<SelectListItem> GetCategare();
    }
}
