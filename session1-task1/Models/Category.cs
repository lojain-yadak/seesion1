using System.ComponentModel.DataAnnotations;

namespace session1_task1.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(10)]
    public string Name { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(50)]
        public string Description { get; set; }
}
}
