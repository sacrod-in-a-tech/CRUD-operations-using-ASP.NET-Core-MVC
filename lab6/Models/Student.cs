using System.ComponentModel.DataAnnotations;

namespace lab6.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Department { get; set; }

        public string Address { get; set; }
    }
}
