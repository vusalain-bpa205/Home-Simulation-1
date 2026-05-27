using System.ComponentModel.DataAnnotations;

namespace HomeSimulation1.Areas.Admin.ViewModels.Employee
{
    public record CreateEmployeeVM
    {
        [Required(ErrorMessage = "Name is empty")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Name must be 3-20 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is empty")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Surname must be 3-20 characters")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Choose position")]
        public int PositionId { get; set; }

        [Required(ErrorMessage = "Select image")]
        public IFormFile? ImageFile { get; set; }
    }
}

