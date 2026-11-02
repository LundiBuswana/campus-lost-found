using System.ComponentModel.DataAnnotations;

namespace MVC_Campus_Lost_Found.Models
{
    public class AppUser
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        // I only save the hash of the password, never the real password
        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;
    }
}