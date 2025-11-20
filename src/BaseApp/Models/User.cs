using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mindra.Models
{
    public class User
    {
        [Key]
        public Guid IdUser { get; set; } = Guid.NewGuid();


        [Required]
        public required string Name { get; set; }

        [Required, EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        [Required]
        public required string Address { get; set; }
        
        [Required]
        [ MaxLength(50) ]
        public required string PhoneNumber { get; set; }

        [Required]
        public string Role { get; set; } = "user";

        [Required]
        public string Status { get; set; } = "active";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Tambahkan properti lain sesuai kebutuhan
    }
}