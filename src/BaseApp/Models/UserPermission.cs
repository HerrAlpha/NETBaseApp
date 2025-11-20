using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mindra.Models
{
    public class UserPermission
    {
        [Key]
        public Guid IdUserPermission { get; set; } = Guid.NewGuid();

        [ForeignKey("User")]
        public Guid IdUser { get; set; }
        public User? User { get; set; }

        [Required]
        public required string Permission { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Tambahkan properti lain sesuai kebutuhan
    }
}