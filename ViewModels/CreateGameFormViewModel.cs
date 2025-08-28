using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.ViewModels
{
    public class CreateGameFormViewModel
    {
        [MaxLength(500)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2500)]
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }

        public IEnumerable<SelectListItem> Categoreies { get; set; } = Enumerable.Empty<SelectListItem>();

        public List<int> SelectDev{ get; set; } =new List<int>();

        public IEnumerable<SelectListItem> Devices { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
