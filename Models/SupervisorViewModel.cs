using System.ComponentModel.DataAnnotations;

namespace Student_Project_Allocation_System.Models
{
    public class SupervisorViewModel
    {
        public int? SupervisorID { get; set; }

        [Required(ErrorMessage = "Supervisor Name is required")]
        public string SupervisorName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter valid email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please select department")]
        public int? DepartmentID { get; set; }

        public string? DepartmentName { get; set; }
    }
}
