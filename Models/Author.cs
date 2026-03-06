using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreEFProject1.Models
{
    [Table("Writers")] // Map this class to table named "Writers"
    public class Author
    {
        public int Id { get; set; }

        [Required]       // Name is required (NOT NULL)
        [MaxLength(100)] // Maximum length 100 characters
        public string Name { get; set; }

        public string? Country { get; set; }
    }
}