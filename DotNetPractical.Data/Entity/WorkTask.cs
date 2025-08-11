using System.ComponentModel.DataAnnotations;

namespace DotNetPractical.Data.Entity
{
    public class WorkTask
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }
}
