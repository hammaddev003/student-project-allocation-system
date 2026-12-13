using System.ComponentModel.DataAnnotations;

namespace Student_Project_Allocation_System.Models
{
    public class AllocationViewModel
    {
        public int AllocationID { get; set; }

        [Required(ErrorMessage = "Please select student")]
        public int? StudentID { get; set; }

        [Required(ErrorMessage = "Please select project")]
        public int? ProjectID { get; set; }

        public string? StudentName { get; set; }

        public string? ProjectTitle { get; set; }

        public DateTime AllocationDate { get; set; }
    }
}
