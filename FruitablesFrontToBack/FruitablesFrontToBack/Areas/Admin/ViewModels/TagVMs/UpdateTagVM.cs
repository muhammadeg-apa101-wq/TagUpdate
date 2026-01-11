using System.ComponentModel.DataAnnotations;

namespace FruitablesFrontToBack.Areas.Admin.ViewModels.TagVMs
{
    public class UpdateTagVM
    {
        [Required]
        public string Name { get; set; }
    }
}
