using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mindra.Models
{
    public class UserPicture
    {
        [Key]
        public Guid IdUserPicture { get; set; } = Guid.NewGuid();
        
        [ForeignKey("User")]
        public Guid IdUser { get; set; }
        public User? User { get; set; }
        
        [Required]
        public required string FileName { get; set; }

        // Tambahkan properti lain sesuai kebutuhan

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}