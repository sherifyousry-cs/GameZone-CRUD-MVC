using GameZone.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Server
{
    public class Categreserver : ICategareServer
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public Categreserver(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public IEnumerable<SelectListItem> GetCategare()
        {
            return _applicationDbContext.Categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).OrderBy(c => c.Text) 
            .AsNoTracking()
            .ToList();
        }
    }
}
