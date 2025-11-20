using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mindra.Models
{
    public class PersonalAccessToken
    {
        [Key]
        public Guid IdPersonalAccessToken { get; set; } = Guid.NewGuid();

        [Required]
        public string TokenableType { get; set; }

        [Required]
        public Guid TokenableId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Token { get; set; }

        public string Abilities { get; set; }

        public DateTime? LastUsedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}