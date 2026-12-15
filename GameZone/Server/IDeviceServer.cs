using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.Server
{
    public interface IDeviceServer
    {
        public IEnumerable<SelectListItem> GetListItems();
    }
}
