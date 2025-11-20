using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mindra.Models
{
    public class GoogleAuth
    {
        [Key]
        public Guid IdGoogleAuth { get; set; } = Guid.NewGuid();
        
        [ForeignKey("User")]
        public Guid IdUser { get; set; }
        public User? User { get; set; }

        // ID unik dari Google (sub dari Google JWT)
        [Required]
        [MaxLength(50)]
        public string GoogleId { get; set; } = string.Empty;
        
        [Required]
        [Column(TypeName = "LONGTEXT")]
        public string GoogleToken { get; set; } = string.Empty;


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}