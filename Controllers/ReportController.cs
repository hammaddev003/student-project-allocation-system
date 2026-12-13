using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Student_Project_Allocation_System.Models;

namespace Student_Project_Allocation_System.Controllers
{
    public class ReportController : Controller
    {
        private readonly IConfiguration _configuration;

        public ReportController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult StudentAllocationReport()
        {
            List<StudentAllocationReportVM> list = new();

            using SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
    SELECT
        s.StudentName,
        p.ProjectTitle,
        sup.SupervisorName,
        pa.ApplicationDate
    FROM ProjectApplications pa
    INNER JOIN Students s
        ON pa.StudentID = s.StudentID
    INNER JOIN Projects p
        ON pa.ProjectID = p.ProjectID
    INNER JOIN Supervisors sup
        ON p.SupervisorID = sup.SupervisorID";

            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new StudentAllocationReportVM
                {
                    StudentName = dr["StudentName"].ToString(),
                    ProjectTitle = dr["ProjectTitle"].ToString(),
                    SupervisorName = dr["SupervisorName"].ToString(),
                    AllocationDate = Convert.ToDateTime(dr["ApplicationDate"])
                });
            }

            return View(list);
        }

        public IActionResult DepartmentStudentReport()
        {
            List<DepartmentStudentReportVM> list = new();

            using SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
SELECT
    d.DepartmentName,
    COUNT(DISTINCT s.StudentID) AS TotalStudents,
    COUNT(DISTINCT sup.SupervisorID) AS TotalSupervisors
FROM Departments d
LEFT JOIN Students s
    ON d.DepartmentID = s.DepartmentID
LEFT JOIN Supervisors sup
    ON d.DepartmentID = sup.DepartmentID
GROUP BY d.DepartmentName";

            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new DepartmentStudentReportVM
                {
                    DepartmentName = dr["DepartmentName"].ToString(),
                    TotalStudents = Convert.ToInt32(dr["TotalStudents"]),
                    TotalSupervisors = Convert.ToInt32(dr["TotalSupervisors"])
                });
            }

            return View(list);
        }

        public IActionResult StudentStatusReport()
        {
            List<StudentStatusReportVM> list = new();

            using SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
SELECT * FROM (
    SELECT
        s.StudentID,
        s.StudentName,
        COUNT(DISTINCT app.ApplicationID) AS TotalApplications,
        CASE
            WHEN app.StudentID IS NULL
                THEN 'Unallocated'
            ELSE 'Allocated'
        END AS Status
    FROM Students s
    LEFT JOIN ProjectApplications app
        ON s.StudentID = app.StudentID
    --LEFT JOIN ProjectAllocations pa
    --    ON s.StudentID = pa.StudentID
    GROUP BY
        s.StudentID,
        s.StudentName,
        app.StudentID
) A 
ORDER BY A.TotalApplications DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new StudentStatusReportVM
                {
                    StudentID = Convert.ToInt32(dr["StudentID"]),
                    StudentName = dr["StudentName"].ToString(),
                    TotalApplications = Convert.ToInt32(dr["TotalApplications"]),
                    Status = dr["Status"].ToString()
                });
            }

            return View(list);
        }

        public IActionResult SupervisorWorkloadReport()
        {
            List<SupervisorWorkloadReportVM> list = new();

            using SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
    SELECT
        sup.SupervisorName,
        COUNT(DISTINCT p.ProjectID) AS TotalProjects,
        COUNT(pa.StudentID) AS TotalAllocatedStudents
    FROM Supervisors sup
    LEFT JOIN Projects p
        ON sup.SupervisorID = p.SupervisorID
    LEFT JOIN ProjectApplications pa
        ON p.ProjectID = pa.ProjectID
    GROUP BY sup.SupervisorName";

            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SupervisorWorkloadReportVM
                {
                    SupervisorName = dr["SupervisorName"].ToString(),
                    TotalProjects = Convert.ToInt32(dr["TotalProjects"]),
                    TotalAllocatedStudents = Convert.ToInt32(dr["TotalAllocatedStudents"])
                });
            }

            return View(list);
        }

        public IActionResult ProjectCapacityReport()
        {
            List<ProjectCapacityReportVM> list = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
    SELECT
        p.ProjectTitle,
        p.MaxStudents,
        COUNT(pa.StudentID) AS AllocatedStudents,
        p.MaxStudents - COUNT(pa.StudentID) AS RemainingSeats
    FROM Projects p
    LEFT JOIN ProjectApplications pa
        ON p.ProjectID = pa.ProjectID
    GROUP BY
        p.ProjectTitle,
        p.MaxStudents";

            SqlCommand cmd =
                new SqlCommand(query, con);

            SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new ProjectCapacityReportVM
                {
                    ProjectTitle =
                        dr["ProjectTitle"].ToString(),

                    MaxStudents =
                        Convert.ToInt32(dr["MaxStudents"]),

                    AllocatedStudents =
                        Convert.ToInt32(dr["AllocatedStudents"]),

                    RemainingSeats =
                        Convert.ToInt32(dr["RemainingSeats"])
                });
            }

            return View(list);
        }
    }
}
