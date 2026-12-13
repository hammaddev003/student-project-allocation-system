using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Student_Project_Allocation_System.Models;
using System.Data;

namespace Student_Project_Allocation_System.Controllers
{
    public class ManagementController : Controller
    {
        private readonly IConfiguration _configuration;

        public ManagementController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private List<SelectListItem> GetDepartments()
        {
            List<SelectListItem> list = new();

            string conStr =
                _configuration.GetConnectionString("DBCS");

            using SqlConnection con =
                new SqlConnection(conStr);

            con.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "SELECT * FROM Departments",
                    con);

            SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SelectListItem
                {
                    Value =
                        dr["DepartmentID"].ToString(),

                    Text =
                        dr["DepartmentName"].ToString()
                });
            }

            return list;
        }

        private List<SelectListItem> GetSupervisors()
        {
            List<SelectListItem> list = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "SELECT * FROM Supervisors",
                    con);

            SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SelectListItem
                {
                    Value =
                        dr["SupervisorID"].ToString(),

                    Text =
                        dr["SupervisorName"].ToString()
                });
            }

            return list;
        }

        private List<SelectListItem> GetProjects()
        {
            List<SelectListItem> list = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "SELECT ProjectID, ProjectTitle FROM Projects",
                    con);

            SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SelectListItem
                {
                    Value = dr["ProjectID"].ToString(),
                    Text = dr["ProjectTitle"].ToString()
                });
            }

            return list;
        }

        private List<SelectListItem> GetStudents()
        {
            List<SelectListItem> list = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "SELECT StudentID, StudentName FROM Students",
                    con);

            SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SelectListItem
                {
                    Value = dr["StudentID"].ToString(),
                    Text = dr["StudentName"].ToString()
                });
            }

            return list;
        }


        /////
        ///Student CRUD operations will be implemented here
        /////

        public IActionResult StudentList(string search)
        {
            List<StudentViewModel> students = new();

            string conStr =
                _configuration.GetConnectionString("DBCS");

            using SqlConnection con =
                new SqlConnection(conStr);

            con.Open();

            string query = @"
        SELECT
            s.*,
            d.DepartmentName
        FROM Students s
        INNER JOIN Departments d
            ON s.DepartmentID = d.DepartmentID";

            if (!string.IsNullOrEmpty(search))
            {
                query += @"
WHERE
    LOWER(s.RollNo) LIKE @Search
    OR LOWER(s.StudentName) LIKE @Search
    OR LOWER(s.Semester) LIKE @Search
    OR LOWER(d.DepartmentName) LIKE @Search
    OR LOWER(s.Email) LIKE @Search        
";
            }


            SqlCommand cmd = new SqlCommand(query, con);

            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@Search", "%" + search.ToLower() + "%");

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                students.Add(new StudentViewModel
                {
                    StudentID =
                        Convert.ToInt32(dr["StudentID"]),

                    RollNo =
                        dr["RollNo"].ToString(),

                    StudentName =
                        dr["StudentName"].ToString(),

                    Email =
                        dr["Email"].ToString(),

                    Semester =
                        Convert.ToInt32(dr["Semester"]),

                    DepartmentID =
                        Convert.ToInt32(dr["DepartmentID"]),

                    DepartmentName =
                        dr["DepartmentName"].ToString()
                });
            }

            ViewBag.Search = search;
            return View(students);
        }

        public IActionResult StudentCreate()
        {
            ViewBag.Departments = GetDepartments();
            return View();
        }

        [HttpPost]
        public IActionResult StudentCreate(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = GetDepartments();

                return View(model);
            }

            string conStr =
                _configuration.GetConnectionString("DBCS");

            using SqlConnection con =
                new SqlConnection(conStr);

            con.Open();

            // Check Roll No
            SqlCommand rollNoCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Students WHERE RollNo = @RollNo",
                con);

            rollNoCmd.Parameters.AddWithValue("@RollNo", model.RollNo);
            int rollNoExists = (int)rollNoCmd.ExecuteScalar();
            if (rollNoExists > 0)
            {
                TempData["Error"] = "Roll Number already exists.";
                ViewBag.Departments = GetDepartments();
                return View(model);
            }

            // Check Email
            SqlCommand emailCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Students WHERE Email = @Email",
                con);

            emailCmd.Parameters.AddWithValue("@Email", model.Email);
            int emailExists = (int)emailCmd.ExecuteScalar();
            if (emailExists > 0)
            {
                TempData["Error"] = "Email already exists.";
                ViewBag.Departments = GetDepartments();
                return View(model);
            }

            string query = @"
    INSERT INTO Students
    (
        RollNo,
        StudentName,
        Email,
        Semester,
        DepartmentID
    )
    VALUES
    (
        @RollNo,
        @StudentName,
        @Email,
        @Semester,
        @DepartmentID
    )";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@RollNo", model.RollNo);
            cmd.Parameters.AddWithValue("@StudentName", model.StudentName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Semester", model.Semester);
            cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);

            cmd.ExecuteNonQuery();

            TempData["Success"] = "Student added successfully.";

            return RedirectToAction("StudentList");
        }

        public IActionResult StudentEdit(int id)
        {
            StudentViewModel model = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "SELECT * FROM Students WHERE StudentID=@Id",
                    con);

            cmd.Parameters.AddWithValue("@Id", id);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                model.StudentID = Convert.ToInt32(dr["StudentID"]);
                model.RollNo = dr["RollNo"].ToString();
                model.StudentName = dr["StudentName"].ToString();
                model.Email = dr["Email"].ToString();
                model.Semester = Convert.ToInt32(dr["Semester"]);
                model.DepartmentID = Convert.ToInt32(dr["DepartmentID"]);
            }

            ViewBag.Departments = GetDepartments();

            return View("StudentCreate", model);
        }

        [HttpPost]
        public IActionResult StudentEdit(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = GetDepartments();
                return View("StudentCreate", model);
            }

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            // Check Roll No
            SqlCommand rollNoCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Students WHERE RollNo = @RollNo",
                con);

            rollNoCmd.Parameters.AddWithValue("@RollNo", model.RollNo);
            int rollNoExists = (int)rollNoCmd.ExecuteScalar();
            if (rollNoExists > 0)
            {
                TempData["Error"] = "Roll Number already exists.";
                ViewBag.Departments = GetDepartments();
                return View(model);
            }

            // Check Email
            SqlCommand emailCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Students WHERE Email = @Email",
                con);

            emailCmd.Parameters.AddWithValue("@Email", model.Email);
            int emailExists = (int)emailCmd.ExecuteScalar();
            if (emailExists > 0)
            {
                TempData["Error"] = "Email already exists.";
                ViewBag.Departments = GetDepartments();
                return View(model);
            }

            SqlCommand cmd = new SqlCommand(@"
        UPDATE Students
        SET
            RollNo = @RollNo,
            StudentName = @StudentName,
            Email = @Email,
            Semester = @Semester,
            DepartmentID = @DepartmentID
        WHERE StudentID = @StudentID", con);

            cmd.Parameters.AddWithValue("@StudentID", model.StudentID);
            cmd.Parameters.AddWithValue("@RollNo", model.RollNo);
            cmd.Parameters.AddWithValue("@StudentName", model.StudentName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Semester", model.Semester);
            cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);

            cmd.ExecuteNonQuery();

            TempData["Success"] = "Student updated successfully";

            return RedirectToAction("StudentList");
        }

        public IActionResult DeleteStudent(int id)
        {
            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "DELETE FROM Students WHERE StudentID=@Id",
                    con);

            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();

            TempData["Success"] =
                "Student deleted successfully";

            return RedirectToAction("StudentList");

        }

        

        /////
        ///Supervisor CRUD operations will be implemented here
        /////

        public IActionResult SupervisorList(string search)
        {
            List<SupervisorViewModel> supervisors = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
SELECT
    s.*,
    d.DepartmentName
FROM Supervisors s
INNER JOIN Departments d
    ON s.DepartmentID = d.DepartmentID ";

            if (!string.IsNullOrWhiteSpace(search))
            {
                query += @"
        WHERE
            LOWER(SupervisorName) LIKE @Search
            OR LOWER(Email) LIKE @Search
            OR LOWER(DepartmentName) LIKE @Search";
            }

            SqlCommand cmd = new SqlCommand(query, con);

            if (!string.IsNullOrWhiteSpace(search))
            {
                cmd.Parameters.AddWithValue(
                    "@Search",
                    "%" + search.ToLower() + "%");
            }

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                supervisors.Add(new SupervisorViewModel
                {
                    SupervisorID =
                        Convert.ToInt32(dr["SupervisorID"]),

                    SupervisorName =
                        dr["SupervisorName"].ToString(),

                    Email =
                        dr["Email"].ToString(),

                    DepartmentID =
                        Convert.ToInt32(dr["DepartmentID"]),

                    DepartmentName =
                        dr["DepartmentName"].ToString()
                });
            }

            ViewBag.Search = search;

            return View(supervisors);
        }

        public IActionResult SupervisorCreate()
        {
            ViewBag.Departments = GetDepartments();
            return View();
        }

        [HttpPost]
        public IActionResult SupervisorCreate(SupervisorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = GetDepartments();
                return View(model);
            }

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand emailCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Supervisors WHERE Email=@Email",
                con);

            emailCmd.Parameters.AddWithValue("@Email", model.Email);
            if ((int)emailCmd.ExecuteScalar() > 0)
            {
                TempData["Error"] = "Email already exists";
                ViewBag.Departments = GetDepartments();
                return View(model);
            }

            SqlCommand cmd = new SqlCommand(@"
    INSERT INTO Supervisors
    (
        SupervisorName,
        Email,
        DepartmentID
    )
    VALUES
    (
        @SupervisorName,
        @Email,
        @DepartmentID
    )", con);

            cmd.Parameters.AddWithValue(
                "@SupervisorName",
                model.SupervisorName);

            cmd.Parameters.AddWithValue(
                "@Email",
                model.Email);

            cmd.Parameters.AddWithValue(
                "@DepartmentID",
                model.DepartmentID);

            cmd.ExecuteNonQuery();

            TempData["Success"] =
                "Supervisor added successfully";

            return RedirectToAction("SupervisorList");
        }

        public IActionResult SupervisorEdit(int id)
        {
            SupervisorViewModel model = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "SELECT * FROM Supervisors WHERE SupervisorID=@Id",
                    con);

            cmd.Parameters.AddWithValue("@Id", id);

            SqlDataReader dr =
                cmd.ExecuteReader();

            if (dr.Read())
            {
                model.SupervisorID =
                    Convert.ToInt32(dr["SupervisorID"]);

                model.SupervisorName =
                    dr["SupervisorName"].ToString();

                model.Email =
                    dr["Email"].ToString();

                model.DepartmentID =
                    Convert.ToInt32(dr["DepartmentID"]);
            }

            ViewBag.Departments = GetDepartments();
            return View("SupervisorCreate",model);
        }

        [HttpPost]
        public IActionResult SupervisorEdit(SupervisorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = GetDepartments();
                return View(model);
            }

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand emailCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Supervisors WHERE Email=@Email",
                con);

            emailCmd.Parameters.AddWithValue("@Email", model.Email);
            if ((int)emailCmd.ExecuteScalar() > 0)
            {
                TempData["Error"] = "Email already exists";
                ViewBag.Departments = GetDepartments();
                return View(model);
            }

            SqlCommand cmd = new SqlCommand(@"
    UPDATE Supervisors
    SET
        SupervisorName=@SupervisorName,
        Email=@Email,
        DepartmentID=@DepartmentID
    WHERE SupervisorID=@SupervisorID", con);

            cmd.Parameters.AddWithValue(
                "@SupervisorID",
                model.SupervisorID);

            cmd.Parameters.AddWithValue(
                "@SupervisorName",
                model.SupervisorName);

            cmd.Parameters.AddWithValue(
                "@Email",
                model.Email);

            cmd.Parameters.AddWithValue(
                "@DepartmentID",
                model.DepartmentID);

            cmd.ExecuteNonQuery();

            TempData["Success"] =
                "Supervisor updated successfully";

            return RedirectToAction("SupervisorList");
        }

        public IActionResult DeleteSupervisor(int id)
        {
            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            //project check
            SqlCommand emailCmd = new SqlCommand(
                "SELECT COUNT(*)\r\n FROM Projects\r\n WHERE SupervisorID = @SupervisorID",
                con);

            emailCmd.Parameters.AddWithValue("@SupervisorID", id);
            if ((int)emailCmd.ExecuteScalar() > 0)
            {
                TempData["Error"] = "Supervisor cannot be deleted because projects are assigned.";
                return RedirectToAction("SupervisorList");
            }


            SqlCommand cmd =
                new SqlCommand(
                    "DELETE FROM Supervisors WHERE SupervisorID=@Id",
                    con);

            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();

            TempData["Success"] =
                "Supervisor deleted successfully";

            return RedirectToAction("SupervisorList");
        }

        /////
        ///Project CRUD operations will be implemented here
        /////

        public IActionResult ProjectList(string search)
        {
            List<ProjectViewModel> projects = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
    SELECT
        p.*,
        s.SupervisorName
    FROM Projects p
    INNER JOIN Supervisors s
        ON p.SupervisorID = s.SupervisorID";

            if (!string.IsNullOrWhiteSpace(search))
            {
                query += @"
        WHERE
            LOWER(p.ProjectTitle) LIKE @Search
            OR LOWER(p.Description) LIKE @Search
            OR LOWER(p.MaxStudents) LIKE @Search
            OR LOWER(s.SupervisorName) LIKE @Search";
            }

            SqlCommand cmd = new SqlCommand(query, con);

            if (!string.IsNullOrWhiteSpace(search))
            {
                cmd.Parameters.AddWithValue("@Search", "%" + search.ToLower() + "%");
            }

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                projects.Add(new ProjectViewModel
                {
                    ProjectID = Convert.ToInt32(dr["ProjectID"]),
                    ProjectTitle = dr["ProjectTitle"].ToString(),
                    Description = dr["Description"].ToString(),
                    MaxStudents = Convert.ToInt32(dr["MaxStudents"]),
                    SupervisorID = Convert.ToInt32(dr["SupervisorID"]),
                    SupervisorName = dr["SupervisorName"].ToString()
                });
            }

            ViewBag.Search = search;

            return View(projects);
        }

        public IActionResult ProjectCreate()
        {
            ViewBag.Supervisors = GetSupervisors();
            return View();
        }

        [HttpPost]
        public IActionResult ProjectCreate(ProjectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Supervisors = GetSupervisors();
                return View(model);
            }

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Projects WHERE ProjectTitle=@ProjectTitle",con);
            checkCmd.Parameters.AddWithValue("@ProjectTitle", model.ProjectTitle);
            if ((int)checkCmd.ExecuteScalar() > 0)
            {
                TempData["Error"] = "Project already exists";
                ViewBag.Supervisors = GetSupervisors();
                return View(model);
            }

            SqlCommand cmd = new SqlCommand(@"
    INSERT INTO Projects
    (
        ProjectTitle,
        Description,
        MaxStudents,
        SupervisorID
    )
    VALUES
    (
        @ProjectTitle,
        @Description,
        @MaxStudents,
        @SupervisorID
    )", con);

            cmd.Parameters.AddWithValue("@ProjectTitle", model.ProjectTitle);
            cmd.Parameters.AddWithValue("@Description", model.Description);
            cmd.Parameters.AddWithValue("@MaxStudents", model.MaxStudents);
            cmd.Parameters.AddWithValue("@SupervisorID", model.SupervisorID);

            cmd.ExecuteNonQuery();

            TempData["Success"] =
                "Project added successfully";

            return RedirectToAction("ProjectList");
        }

        public IActionResult ProjectEdit(int id)
        {
            ProjectViewModel model = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Projects WHERE ProjectID=@Id",
                con);

            cmd.Parameters.AddWithValue("@Id", id);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                model.ProjectID =
                    Convert.ToInt32(dr["ProjectID"]);

                model.ProjectTitle =
                    dr["ProjectTitle"].ToString();

                model.Description =
                    dr["Description"].ToString();

                model.MaxStudents =
                    Convert.ToInt32(dr["MaxStudents"]);

                model.SupervisorID =
                    Convert.ToInt32(dr["SupervisorID"]);
            }

            ViewBag.Supervisors = GetSupervisors();

            return View("ProjectCreate", model);
        }

        [HttpPost]
        public IActionResult ProjectEdit(ProjectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Supervisors = GetSupervisors();

                return View("ProjectCreate", model);
            }

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd = new SqlCommand(@"
    UPDATE Projects
    SET
        ProjectTitle=@ProjectTitle,
        Description=@Description,
        MaxStudents=@MaxStudents,
        SupervisorID=@SupervisorID
    WHERE ProjectID=@ProjectID", con);

            cmd.Parameters.AddWithValue("@ProjectID", model.ProjectID);
            cmd.Parameters.AddWithValue("@ProjectTitle", model.ProjectTitle);
            cmd.Parameters.AddWithValue("@Description", model.Description);
            cmd.Parameters.AddWithValue("@MaxStudents", model.MaxStudents);
            cmd.Parameters.AddWithValue("@SupervisorID", model.SupervisorID);

            cmd.ExecuteNonQuery();

            TempData["Success"] =
                "Project updated successfully";

            return RedirectToAction("ProjectList");
        }

        public IActionResult DeleteProject(int id)
        {
            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM ProjectApplications WHERE ProjectID=@Id",
                con);

            checkCmd.Parameters.AddWithValue("@Id", id);

            int count = (int)checkCmd.ExecuteScalar();

            if (count > 0)
            {
                TempData["Error"] =
                    "Project cannot be deleted because applications exist.";

                return RedirectToAction("ProjectList");
            }

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Projects WHERE ProjectID=@Id",
                con);

            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();

            TempData["Success"] =
                "Project deleted successfully";

            return RedirectToAction("ProjectList");
        }

        /////
        ///Project Application operations will be implemented here
        /////

        public IActionResult ApplicationList(string search)
        {
            List<ApplicationViewModel> applications = new();

            using SqlConnection con =
                new SqlConnection(
                    _configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
    SELECT
        pa.ApplicationID,
        s.StudentName,
        p.ProjectTitle,
        pa.ApplicationDate,
        pa.Status
    FROM ProjectApplications pa
    INNER JOIN Students s
        ON pa.StudentID = s.StudentID
    INNER JOIN Projects p
        ON pa.ProjectID = p.ProjectID";

            if (!string.IsNullOrWhiteSpace(search))
            {
                query += @"
WHERE
    LOWER(s.StudentName) LIKE @Search
    OR LOWER(p.ProjectTitle) LIKE @Search
    OR LOWER(pa.ApplicationDate) LIKE @Search
    OR LOWER(pa.Status) LIKE @Search";
            }

            query += @"
    Order by p.ProjectTitle ";

            SqlCommand cmd =
                new SqlCommand(query, con);

            if (!string.IsNullOrWhiteSpace(search))
            {
                cmd.Parameters.AddWithValue("@Search", "%" + search.ToLower() + "%");
            }

            SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                applications.Add(new ApplicationViewModel
                {
                    ApplicationID =
                        Convert.ToInt32(dr["ApplicationID"]),

                    StudentName =
                        dr["StudentName"].ToString(),

                    ProjectTitle =
                        dr["ProjectTitle"].ToString(),

                    ApplicationDate =
                        Convert.ToDateTime(
                            dr["ApplicationDate"]),

                    Status =
                        dr["Status"].ToString()
                });
            }

            ViewBag.Search = search;

            return View(applications);
        }

        public IActionResult ApplicationCreate()
        {
            ViewBag.Students = GetStudents();
            ViewBag.Projects = GetProjects();

            return View();
        }

        [HttpPost]
        public IActionResult ApplicationCreate(ApplicationViewModel model)
        {
            ViewBag.Students = GetStudents();
            ViewBag.Projects = GetProjects();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand checkCmd =
                new SqlCommand(@"
        SELECT COUNT(*)
        FROM ProjectApplications
        WHERE StudentID=@StudentID
        AND ProjectID=@ProjectID", con);

            checkCmd.Parameters.AddWithValue("@StudentID", model.StudentID);
            checkCmd.Parameters.AddWithValue("@ProjectID", model.ProjectID);
            int count = (int)checkCmd.ExecuteScalar();
            if (count > 0)
            {
                TempData["Error"] = "This student has already applied for this project.";
                return View(model);
            }


        //    SqlCommand checkCmd1 =
        //        new SqlCommand(@"
        //SELECT COUNT(*)
        //FROM ProjectApplications
        //WHERE StudentID=@StudentID", con);

        //    checkCmd1.Parameters.AddWithValue("@StudentID", model.StudentID);
        //    int count1 = (int)checkCmd1.ExecuteScalar();
        //    if (count1 > 0)
        //    {
        //        TempData["Error"] = "This student has already applied for another project.";
        //        return View(model);
        //    }

            SqlCommand cmd =
                new SqlCommand(@"
        INSERT INTO ProjectApplications
        (
            StudentID,
            ProjectID
        )
        VALUES
        (
            @StudentID,
            @ProjectID
        )", con);

            cmd.Parameters.AddWithValue(
                "@StudentID",
                model.StudentID);

            cmd.Parameters.AddWithValue(
                "@ProjectID",
                model.ProjectID);

            cmd.ExecuteNonQuery();

            TempData["Success"] = "Application submitted successfully";

            return RedirectToAction("ApplicationList");
        }

        public IActionResult UpdateApplicationStatus(int id, string status)
        {
            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            SqlCommand cmd =
                new SqlCommand(@"
        UPDATE ProjectApplications
        SET Status = @Status
        WHERE ApplicationID = @Id", con);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Status", status);

            cmd.ExecuteNonQuery();

            TempData["Success"] = "Application status updated successfully.";

            return RedirectToAction("ApplicationList");
        }

        /////
        ///Project Allocation operations will be implemented here
        /////

        public IActionResult AllocationList()
        {
            List<AllocationViewModel> allocations = new();

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DBCS"));

            con.Open();

            string query = @"
    SELECT
        pa.AllocationID,
        s.StudentName,
        p.ProjectTitle,
        pa.AllocationDate
    FROM ProjectAllocations pa
    INNER JOIN Students s
        ON pa.StudentID = s.StudentID
    INNER JOIN Projects p
        ON pa.ProjectID = p.ProjectID";

            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                allocations.Add(new AllocationViewModel
                {
                    AllocationID = Convert.ToInt32(dr["AllocationID"]),
                    StudentName = dr["StudentName"].ToString(),
                    ProjectTitle = dr["ProjectTitle"].ToString(),
                    AllocationDate = Convert.ToDateTime(dr["AllocationDate"])
                });
            }

            return View(allocations);
        }

        public IActionResult AllocationCreate()
        {
            ViewBag.Students = GetStudents();
            ViewBag.Projects = GetProjects();

            return View();
        }

        [HttpPost]
        public IActionResult AllocationCreate(AllocationViewModel model)
        {
            ViewBag.Students = GetStudents();
            ViewBag.Projects = GetProjects();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DBCS"));

                con.Open();

                SqlCommand cmd = new SqlCommand("sp_AllocateProjectTransaction", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentID", model.StudentID);

                cmd.Parameters.AddWithValue("@ProjectID", model.ProjectID);

                cmd.ExecuteNonQuery();

                TempData["Success"] = "Project allocated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("AllocationList");
        }
    }
}
