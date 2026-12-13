using System.ComponentModel.DataAnnotations;

namespace Student_Project_Allocation_System.Models
{
    public class StudentViewModel
    {
        public int? StudentID { get; set; }

        [Required(ErrorMessage = "Roll No is required")]
        public string RollNo { get; set; }

        [Required(ErrorMessage = "Student Name is required")]
        public string StudentName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter valid email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        public int? Semester { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a department")]
        [Required(ErrorMessage = "Please select department")]
        public int? DepartmentID { get; set; }


        public string? DepartmentName { get; set; }
    }
}
