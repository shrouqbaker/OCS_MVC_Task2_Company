using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCS_MVC_Task2_Company.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public DateTime BirthDate { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string NationalId { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string Nationality { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string MaritalStatus { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string PersonalPhoto { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public DateTime EntryDate { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string? UserId { get; set; }

        [NotMapped]
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [NotMapped]
        [Required]
        public string Password { get; set; }
    }
}
