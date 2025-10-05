using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatikaCodeFirstRelation.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        [Required]
        public int UserId { get; set; }
        
        // Foreign key navigation property - Her gönderi yalnızca bir kullanıcıya ait
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}
