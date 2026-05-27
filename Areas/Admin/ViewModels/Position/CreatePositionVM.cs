using System.ComponentModel.DataAnnotations;

namespace HomeSimulation1.Areas.Admin.ViewModels.Position
{
    public record CreatePositionVM
    {
        [Required(ErrorMessage = "Name is required")]
        [
          StringLength(30, ErrorMessage = "Name must be max 50 ch"),
          MinLength(2, ErrorMessage = "Name must be min 1 ch")
      ]
        public string Name { get; set; }
    }
}
