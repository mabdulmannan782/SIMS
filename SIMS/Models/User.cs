using System.ComponentModel.DataAnnotations;
namespace SIMS.Models
{
    public class User
    {
        public int Id { get; set; }   // Primary Key

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public int RoleId { get; set; }
        public Role? Role { get; set; }
    }
}
