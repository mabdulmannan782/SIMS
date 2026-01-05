namespace SIMS.Models
{
    public class Class
    {
        public int Id { get; set; }   // ✅ Primary Key
        public string Name { get; set; }

        public ICollection<Student>? Students { get; set; }
        public ICollection<Subject>? Subjects { get; set; }
    }
}
