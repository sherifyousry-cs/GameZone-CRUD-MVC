using GameZone.Attributes;
using GameZone.Models;
using GameZone.Setting;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GameZone.ViewModel
{
    public class CreateViewModel
    {
     
        public string Name { get; set; }
        public string Description { get; set; }

        [AllowedExtensions(FileSetting.AllowedExtensions),
              MaxFileSize(FileSetting.MaxFileSizeInBytes)]
       public IFormFile Cover { get; set; }=default!;
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
        [Display(Name = "Devices")]
        public List<int>?  SelectedDevices { get; set; } 

        public IEnumerable<SelectListItem> Devices { get; set; } = Enumerable.Empty<SelectListItem>();



    }
}
