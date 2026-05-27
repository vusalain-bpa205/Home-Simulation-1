using System.ComponentModel.DataAnnotations;

namespace HomeSimulation1.ViewModels.Account
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Username is empty")]
        [StringLength(12, MinimumLength = 3, ErrorMessage = "Username must be 3-12 characters")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Name is empty")]
        [StringLength(15, MinimumLength = 2, ErrorMessage = "Name must be 2-15 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is empty")]
        [StringLength(15, MinimumLength = 2, ErrorMessage = "Surname must be 2-15 characters")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Email is empty")]
        [EmailAddress(ErrorMessage = "Email is wrong")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is empty")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Password must be 5-20 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm password is empty")]
        [Compare("Password", ErrorMessage = "Passwords are different")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
