namespace Student_Project_Allocation_System.Models
{
    public class DashboardVM
    {
        public int TotalStudents { get; set; }
        public int TotalSupervisors { get; set; }
        public int TotalProjects { get; set; }
        public int Departments { get; set; }



        public int TotalAllocations { get; set; }
        public int PendingApplications { get; set; }
        public int ApprovedApplications { get; set; }
        public int RejectedApplications { get; set; }


        public List<DepartmentSummaryVM> DepartmentSummary { get; set; }
        public List<RecentAllocationVM> RecentAllocations { get; set; }

    }

    public class DepartmentSummaryVM
    {
        public string DepartmentName { get; set; }
        public int TotalStudents { get; set; }
        public int TotalSupervisors { get; set; }
        public int TotalProjects { get; set; }
    }

    public class RecentAllocationVM
    {
        public string StudentName { get; set; }
        public string ProjectTitle { get; set; }
        public DateTime ApplicationDate { get; set; }
    }
}
