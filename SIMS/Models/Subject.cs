using System.ComponentModel.DataAnnotations;

namespace SIMS.Models
{
    public class Subject
    {
        public int Id { get; set; }   // Primary Key
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required]
        public int ClassId { get; set; }
        public Class? Class { get; set; }
        [Required]
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
    }
}
