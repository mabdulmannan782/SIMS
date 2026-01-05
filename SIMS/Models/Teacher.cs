using System.ComponentModel.DataAnnotations;

namespace SIMS.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }
        public ICollection<Subject>? Subjects { get; set; }
    }
}
