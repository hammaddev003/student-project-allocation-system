using System.ComponentModel.DataAnnotations;

namespace Student_Project_Allocation_System.Models
{
    public class ProjectViewModel
    {
        public int? ProjectID { get; set; }

        [Required(ErrorMessage = "Project Title is required")]
        public string ProjectTitle { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Max Students is required")]
        public int? MaxStudents { get; set; }

        [Required(ErrorMessage = "Please select supervisor")]
        public int? SupervisorID { get; set; }

        public string? SupervisorName { get; set; }
    }
}
