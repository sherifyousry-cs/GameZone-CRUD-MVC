using GameZone.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Server
{
    public class DeviceSrver : IDeviceServer
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public DeviceSrver(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public IEnumerable<SelectListItem> GetListItems()
        {
            return _applicationDbContext.Devices.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).OrderBy(c => c.Text)
                .AsNoTracking()
                 .ToList();
        }
    }
  
}
