namespace Student_Project_Allocation_System.Models
{
    public class ProjectCapacityReportVM
    {
        public string ProjectTitle { get; set; }

        public int MaxStudents { get; set; }

        public int AllocatedStudents { get; set; }

        public int RemainingSeats { get; set; }
    }
}
