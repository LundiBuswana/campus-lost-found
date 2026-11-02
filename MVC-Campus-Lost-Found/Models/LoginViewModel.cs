using System.ComponentModel.DataAnnotations;

namespace MVC_Campus_Lost_Found.Models
{
    // This class only carries what the login form sends. It is not a database table.
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter your username.")]
        public string Username { get; set; } = string.Empty;

        // DataType.Password makes the box hide what is typed
        [Required(ErrorMessage = "Please enter your password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // I remember the page the person wanted before I sent them to login
        public string? ReturnUrl { get; set; }
    }
}