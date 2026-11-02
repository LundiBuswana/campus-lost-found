using System.ComponentModel.DataAnnotations;

namespace MVC_Campus_Lost_Found.Models
{
    public class Item
    {
        // I mark this as the primary key. The database makes the numbers itself.
        [Key]
        public int ItemID { get; set; }

        // [Required] and [StringLength] are my validation rules. The messages show on the form.
        [Required(ErrorMessage = "Please enter the item name.")]
        [StringLength(100)]
        [Display(Name = "Item name")]
        public string ItemName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe the item.")]
        [StringLength(500, ErrorMessage = "The description must be 500 characters or fewer.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a category.")]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter where you found it.")]
        [StringLength(100)]
        [Display(Name = "Location found")]
        public string LocationFound { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose the date you found it.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date found")]
        public DateTime DateFound { get; set; }

        // A new item starts as not claimed
        public bool Claimed { get; set; }

        // The ? means this can be empty, because nobody has claimed a new item yet
        [StringLength(100)]
        [Display(Name = "Claimed by")]
        public string? ClaimentName { get; set; }
    }
}