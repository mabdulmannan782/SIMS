using System.ComponentModel.DataAnnotations;

namespace SIMS.Models
{
    public class Guardian
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Phone]
        public string Contact { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public ICollection<Student>? Students { get; set; }
    }
}
