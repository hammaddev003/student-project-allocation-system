using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Student_Project_Allocation_System.Models;
using System.Diagnostics;

namespace Student_Project_Allocation_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        //public IActionResult Index()
        //{
        //    DashboardVM model = new DashboardVM();

        //    string conStr = _configuration.GetConnectionString("DBCS");

        //    using (SqlConnection con = new SqlConnection(conStr))
        //    {
        //        con.Open();

        //        model.TotalStudents =
        //            Convert.ToInt32(
        //                new SqlCommand(
        //                    "SELECT COUNT(*) FROM Students",
        //                    con).ExecuteScalar());

        //        model.TotalSupervisors =
        //            Convert.ToInt32(
        //                new SqlCommand(
        //                    "SELECT COUNT(*) FROM Supervisors",
        //                    con).ExecuteScalar());

        //        model.TotalProjects =
        //            Convert.ToInt32(
        //                new SqlCommand(
        //                    "SELECT COUNT(*) FROM Projects",
        //                    con).ExecuteScalar());

        //        model.TotalAllocations =
        //            Convert.ToInt32(
        //                new SqlCommand(
        //                    "SELECT COUNT(*) FROM ProjectAllocations",
        //                    con).ExecuteScalar());
        //    }

        //    return View(model);
        //}

        public IActionResult Index()
        {
            DashboardVM model = new DashboardVM();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            model.TotalStudents =
                ExecuteScalar(con,
                "SELECT COUNT(*) FROM Students");

            model.TotalSupervisors =
                ExecuteScalar(con,
                "SELECT COUNT(*) FROM Supervisors");

            model.TotalProjects =
                ExecuteScalar(con,
                "SELECT COUNT(*) FROM Projects");

            model.TotalAllocations =
                ExecuteScalar(con,
                "SELECT COUNT(*) FROM ProjectApplications");

            model.PendingApplications =
                ExecuteScalar(con,
                "SELECT COUNT(*) FROM ProjectApplications WHERE Status='Pending'");

            model.ApprovedApplications =
                ExecuteScalar(con,
                "SELECT COUNT(*) FROM ProjectApplications WHERE Status='Approved'");

            model.RejectedApplications =
                ExecuteScalar(con,
                "SELECT COUNT(*) FROM ProjectApplications WHERE Status='Rejected'");

            model.Departments =
                ExecuteScalar(con,
                "SELECT COUNT(*) FROM Departments");

            model.DepartmentSummary = GetDepartmentSummary();
            model.RecentAllocations = GetRecentAllocations();

            return View(model);
        }

        private int ExecuteScalar(SqlConnection con, string query)
        {
            SqlCommand cmd =
                new SqlCommand(query, con);

            return Convert.ToInt32(
                cmd.ExecuteScalar());
        }

        public List<DepartmentSummaryVM> GetDepartmentSummary()
        {
            List<DepartmentSummaryVM> list = new();

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
SELECT
    d.DepartmentName,
    COUNT(DISTINCT s.StudentID) AS TotalStudents,
    COUNT(DISTINCT sup.SupervisorID) AS TotalSupervisors,
    COUNT(DISTINCT p.ProjectID) AS TotalProjects
FROM Departments d
LEFT JOIN Students s
    ON d.DepartmentID = s.DepartmentID
LEFT JOIN Supervisors sup
    ON d.DepartmentID = sup.DepartmentID
LEFT JOIN Projects p
    ON sup.SupervisorID = p.SupervisorID
GROUP BY
    d.DepartmentID,
    d.DepartmentName
ORDER BY d.DepartmentName";

            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new DepartmentSummaryVM
                {
                    DepartmentName = dr["DepartmentName"].ToString(),

                    TotalStudents = Convert.ToInt32(dr["TotalStudents"]),

                    TotalSupervisors = Convert.ToInt32(dr["TotalSupervisors"]),

                    TotalProjects = Convert.ToInt32(dr["TotalProjects"])
                });
            }

            return list;
        }

        public List<RecentAllocationVM> GetRecentAllocations()
        {
            List<RecentAllocationVM> list = new();

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
SELECT TOP 5
    s.StudentName,
    p.ProjectTitle,
    pa.ApplicationDate
FROM ProjectApplications pa
INNER JOIN Students s
    ON pa.StudentID=s.StudentID
INNER JOIN Projects p
    ON pa.ProjectID=p.ProjectID
ORDER BY pa.ApplicationID DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new RecentAllocationVM
                {
                    StudentName = dr["StudentName"].ToString(),
                    ProjectTitle = dr["ProjectTitle"].ToString(),
                    ApplicationDate = Convert.ToDateTime(dr["ApplicationDate"])
                });
            }

            return list;
        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
