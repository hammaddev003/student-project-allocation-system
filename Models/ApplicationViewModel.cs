using System.ComponentModel.DataAnnotations;

namespace Student_Project_Allocation_System.Models
{
    public class ApplicationViewModel
    {
        public int? ApplicationID { get; set; }

        [Required(ErrorMessage = "Please select student")]
        public int? StudentID { get; set; }

        [Required(ErrorMessage = "Please select project")]
        public int? ProjectID { get; set; }

        public string? StudentName { get; set; }

        public string? ProjectTitle { get; set; }

        public DateTime? ApplicationDate { get; set; }

        public string? Status { get; set; }
    }
}
