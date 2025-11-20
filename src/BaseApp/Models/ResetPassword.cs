using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mindra.Models
{
    public class ResetPassword
    {
        [Key]
        public Guid IdResetPassword { get; set; } = Guid.NewGuid();
        
        [ForeignKey("User")]
        public Guid IdUser { get; set; }
        public User? User { get; set; }

        // Token for password reset
        [Required]
        public string Token { get; set; } = Guid.NewGuid().ToString();

        // Expiration time for the token (e.g., valid for 1 hour)
        public DateTime ExpiryDate { get; set; } = DateTime.UtcNow.AddHours(1);

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}