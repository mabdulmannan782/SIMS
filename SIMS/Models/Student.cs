using System.ComponentModel.DataAnnotations;

namespace SIMS.Models
{
    public class Student
    {
        public int Id { get; set; }   // Primary Key

        [Required]
        public string Name { get; set; }

        public DateTime DateOfBirth { get; set; }

        // Foreign Key
        public int ClassId { get; set; }
        public Class? Class { get; set; }

        public int? GuardianId { get; set; }
        public Guardian? Guardian { get; set; }
    }
}
