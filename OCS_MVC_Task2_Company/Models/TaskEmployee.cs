using System.ComponentModel.DataAnnotations;

namespace OCS_MVC_Task2_Company.Models
{
    public class TaskEmployee
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Importance is required")]
        public string Importance { get; set; }

        public int EmployeeId { get; set; }

        public Employee? Employee { get; set; }
      
    }
}
