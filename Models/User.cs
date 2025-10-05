using System.ComponentModel.DataAnnotations;

namespace PatikaCodeFirstRelation.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;
        
        // Navigation property - Bir kullanıcının birden fazla gönderisi olabilir
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}
