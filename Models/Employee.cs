using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(20,ErrorMessage = "Name should not greater than 20")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Mail required")]
        [EmailAddress(ErrorMessage = "Mail should be in correct format")]
        public string mail { get; set; }
        public DateTime joiningdate { get; set; }

        public string gender { get; set; }
    }
}
