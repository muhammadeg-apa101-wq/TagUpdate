using System.ComponentModel.DataAnnotations;

namespace FruitablesFrontToBack.Areas.Admin.ViewModels.TagVMs
{
    public class CreateTagVM
    {
        [Required]
        public string Name { get; set; }
    }
}
