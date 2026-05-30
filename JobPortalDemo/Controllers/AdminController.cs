using JobPortalDemo.Filters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Ajax;

namespace JobPortalDemo.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private string connectionString = "Data Source=MANISH15\\SQLEXPRESS;Initial Catalog=jobportal;Integrated Security=True;";
        // GET: Admin

        public ActionResult Dashboard()
        {
            //if (Session["Email"] == null)
            //{
            //    // Redirect to login if not authenticated
            //    return RedirectToAction("Login", "Home");
            //}
            ViewBag.JoblistCount = JobCount();
            ViewBag.ResumeCount = GetResumeCount();
            ViewBag.Register = RegisterCount();
            ViewBag.Internship = InternshipCount();
            ViewBag.Contact = ContactCount();
            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear();           // Clears all session values
            Session.Abandon();         // Ends the session
            return RedirectToAction("Login", "Home"); // Redirect to login or homepage
        }

        public ActionResult NewJob()
        {
            return View();
        }


        public ActionResult RegisterInfo()
        {
            DataTable dt = new DataTable();
            string query = "Select * from users order by userid desc";
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return View(dt);
        }

        public ActionResult DeleteRegistrationInfo(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "delete from users where UserID=@UserID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            return RedirectToAction("RegisterInfo");
        }

        public ActionResult ContactInfo()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Contact";
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return View(dt);
        }

        public ActionResult DeleteContact(int Id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "delete from Contact where id=@id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", Id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            return RedirectToAction("ContactInfo");
        }

        [HttpPost]
        public ActionResult NewJob(string title, int noofpost, string description, string qualification, string experience,
         string specialization, DateTime lastdatetoapply, string salary, string jobType,
          string CompanyName, HttpPostedFileBase CompanyImage, string website, string email,
          string address)
        {
            string imagePath = null;

            if (CompanyImage != null && CompanyImage.ContentLength > 0)
            {
                string fileName = Path.GetFileName(CompanyImage.FileName);
                string path = Path.Combine(Server.MapPath("~/UploadedLogos/"), fileName);
                CompanyImage.SaveAs(path);
                imagePath = "/UploadedLogos/" + fileName;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Jobs 
                (Title, NoOfPost, Description, Qualification, Experience, Specialization, LastDateToApply,
                Salary, JobType, CompanyName, CompanyImage, Website, Email, Address) 
                VALUES 
                (@Title, @NoOfPost, @Description, @Qualification, @Experience, @Specialization, @LastDateToApply,
                @Salary, @JobType, @CompanyName, @CompanyImage, @Website, @Email, @Address)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@NoOfPost", noofpost);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Qualification", qualification);
                cmd.Parameters.AddWithValue("@Experience", experience);
                cmd.Parameters.AddWithValue("@Specialization", specialization);
                cmd.Parameters.AddWithValue("@LastDateToApply", lastdatetoapply);
                cmd.Parameters.AddWithValue("@Salary", salary);
                cmd.Parameters.AddWithValue("@JobType", jobType);
                cmd.Parameters.AddWithValue("@CompanyName", CompanyName);
                cmd.Parameters.AddWithValue("@CompanyImage", imagePath ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Website", website);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Address", address);


                con.Open();
                int res = cmd.ExecuteNonQuery();
                con.Close();
                if (res > 0)
                {
                    return Content("<script>alert('Successfully');location.href='/Admin/NewJob'</script>");
                }
                else
                {
                    return Content("<script>alert('Not Successfully');location.href='/Admin/NewJob'</script>");
                }
            }

        }

        public ActionResult JobList()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Jobs";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }

            ViewBag.JobData = dt;
            return View();
        }
        public ActionResult DeleteJob(int id)
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Jobs WHERE JobId = @JobId"; // Assuming 'JobId' is your primary key column

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@JobId", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }

            // Redirect to Job List or any other page after deletion
            return RedirectToAction("JobList");
        }

        public ActionResult AddInternship()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddInternship(string title, string company, HttpPostedFileBase logo, string address,
            string salary, string jobtype, string duration, DateTime lastdate, string about, string skill, string perks,
            int noofpost, string website, string qualification, string email, string companyinfo)
        {
            string imagePath = null;

            if (logo != null && logo.ContentLength > 0)
            {
                string fileName = Path.GetFileName(logo.FileName);
                string path = Path.Combine(Server.MapPath("~/UploadedLogos/"), fileName);
                logo.SaveAs(path);
                imagePath = "/UploadedLogos/" + fileName;
            }
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"Insert into internship (title,company,logo,address,salary,jobtype,duration,lastdate,about,skill,perks,noofpost,website,qualification,email,companyinfo)
                values (@title,@company,@logo,@address,@salary,@jobtype,@duration,@lastdate,@about,@skill,@perks,@noofpost,@website,@qualification,@email,@companyinfo)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@company", company);
                cmd.Parameters.AddWithValue("@logo", (object)imagePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@salary", salary);
                cmd.Parameters.AddWithValue("@jobtype", jobtype);
                cmd.Parameters.AddWithValue("@duration", duration);
                cmd.Parameters.AddWithValue("@lastdate", lastdate);
                cmd.Parameters.AddWithValue("@about", about);
                cmd.Parameters.AddWithValue("@skill", skill);
                cmd.Parameters.AddWithValue("@perks", perks);
                cmd.Parameters.AddWithValue("@noofpost", noofpost);
                cmd.Parameters.AddWithValue("@website", website);
                cmd.Parameters.AddWithValue("@qualification", qualification);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@companyinfo", companyinfo);

                con.Open();
                int res = cmd.ExecuteNonQuery();
                con.Close();
                if (res > 0)
                {
                    return Content("<script>alert('Add internship details successfull');location.href='/Admin/Addinternship'</script>");
                }
                else
                {
                    return Content("<script>alert('Add internship details Not successfull');location.href='/Admin/Addinternship'</script>");
                }
            }
        }

        public ActionResult DeleteInternship(int Id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "delete from internship where id=@id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", Id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            return RedirectToAction("InternshipList");
        }

        public ActionResult InternshipList()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "select * from internship";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            ViewBag.InternshipData = dt;
            return View();
        }
        public ActionResult ViewResumes()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Resumes ORDER BY UploadedDate DESC", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            ViewBag.ResumeData = dt;

            return View();
        }
        public ActionResult DeleteResume(int Id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "delete from Resumes where id=@id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", Id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            return RedirectToAction("ViewResumes");
        }
        //here start count of the tables 
        private int GetResumeCount()
        {
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Resumes", con);
                con.Open();
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }
        private int JobCount()
        {
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Jobs", con);
                con.Open();
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }
        private int RegisterCount()
        {
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM users", con);
                con.Open();
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }
        private int InternshipCount()
        {
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Internship", con);
                con.Open();
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }
        private int ContactCount()
        {
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Contact", con);
                con.Open();
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }
        [HttpGet]
        public ActionResult UploadNotes()
        {
            ViewBag.Notes = GetAllNotes();
            return View();
        }

        // POST: UploadNotes
        [HttpPost]
        public ActionResult UploadNotes(string Title, string Description, HttpPostedFileBase NotesFile)
        {
            if (NotesFile != null && NotesFile.ContentLength > 0)
            {
                string fileName = Path.GetFileName(NotesFile.FileName);
                string path = Path.Combine(Server.MapPath("~/UploadedNotes"), fileName);
                NotesFile.SaveAs(path);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Notes (Title, Description, FilePath) VALUES (@Title, @Description, @FilePath)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Title", Title);
                        cmd.Parameters.AddWithValue("@Description", Description);
                        cmd.Parameters.AddWithValue("@FilePath", "/UploadedNotes/" + fileName);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                ViewBag.Message = "Note uploaded successfully!";
            }

            ViewBag.Notes = GetAllNotes();
            return View();
        }

        [HttpPost]
        public ActionResult DeleteNote(int NoteId)
        {
            string filePath = string.Empty;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string getFileQuery = "SELECT FilePath FROM Notes WHERE NoteId = @NoteId";
                SqlCommand getFileCmd = new SqlCommand(getFileQuery, con);
                getFileCmd.Parameters.AddWithValue("@NoteId", NoteId);
                con.Open();
                object result = getFileCmd.ExecuteScalar();
                if (result != null)
                {
                    filePath = Server.MapPath(result.ToString());
                }
                con.Close();

                string deleteQuery = "DELETE FROM Notes WHERE NoteId = @NoteId";
                SqlCommand deleteCmd = new SqlCommand(deleteQuery, con);
                deleteCmd.Parameters.AddWithValue("@NoteId", NoteId);
                con.Open();
                deleteCmd.ExecuteNonQuery();
            }

            if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            TempData["Message"] = "Note deleted successfully!";
            return RedirectToAction("UploadNotes");
        }

        private DataTable GetAllNotes()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Notes ORDER BY NoteId DESC";
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
        //==========================================interview question section=================================================
        // GET: AddInterviewSection
        public ActionResult AddInterviewSection()
        {
            ViewBag.Sections = GetAllSections(); // Get existing sections
            return View();
        }

        [HttpPost]
        public ActionResult AddInterviewSection(FormCollection form)
        {
            string sectionName = form["SectionName"];

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO InterviewSections (SectionName) VALUES (@SectionName)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SectionName", sectionName);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            ViewBag.Message = "Section added successfully!";
            ViewBag.Sections = GetAllSections();
            return View();
        }

        // Delete Section
        public ActionResult DeleteInterviewSection(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM InterviewSections WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("AddInterviewSection");
        }

        // Helper method to fetch all sections
        private List<Dictionary<string, string>> GetAllSections()
        {
            List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, SectionName FROM InterviewSections";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    var row = new Dictionary<string, string>
            {
                { "Id", rdr["Id"].ToString() },
                { "SectionName", rdr["SectionName"].ToString() }
            };
                    list.Add(row);
                }
            }

            return list;
        }


        public ActionResult AddInterviewQuestion()
        {
            List<SelectListItem> sections = new List<SelectListItem>();
            List<Dictionary<string, string>> questions = new List<Dictionary<string, string>>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Populate dropdown
                string secQuery = "SELECT Id, SectionName FROM InterviewSections";
                SqlCommand secCmd = new SqlCommand(secQuery, con);
                con.Open();
                SqlDataReader secReader = secCmd.ExecuteReader();

                while (secReader.Read())
                {
                    sections.Add(new SelectListItem
                    {
                        Value = secReader["Id"].ToString(),
                        Text = secReader["SectionName"].ToString()
                    });
                }

                secReader.Close();

                // Populate question list
                string quesQuery = @"SELECT q.Id, q.Question, q.Answer, s.SectionName 
                             FROM InterviewQuestions q 
                             JOIN InterviewSections s ON q.SectionId = s.Id";
                SqlCommand quesCmd = new SqlCommand(quesQuery, con);
                SqlDataReader quesReader = quesCmd.ExecuteReader();

                while (quesReader.Read())
                {
                    var row = new Dictionary<string, string>
            {
                { "Id", quesReader["Id"].ToString() },
                { "SectionName", quesReader["SectionName"].ToString() },
                { "Question", quesReader["Question"].ToString() },
                { "Answer", quesReader["Answer"].ToString() }
            };
                    questions.Add(row);
                }
            }

            ViewBag.Sections = sections;
            ViewBag.Questions = questions;

            return View();
        }

        [HttpPost]
        public ActionResult AddInterviewQuestion(FormCollection form)
        {
            int sectionId = Convert.ToInt32(form["SectionId"]);
            string question = form["Question"];
            string answer = form["Answer"];

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO InterviewQuestions (SectionId, Question, Answer) VALUES (@SectionId, @Question, @Answer)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SectionId", sectionId);
                cmd.Parameters.AddWithValue("@Question", question);
                cmd.Parameters.AddWithValue("@Answer", answer);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Message"] = "Question uploaded successfully!";
            return RedirectToAction("AddInterviewQuestion");
        }

        public ActionResult DeleteInterviewQuestion(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM InterviewQuestions WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("AddInterviewQuestion");
        }
        public JsonResult GetMonthlyActivityData()
        {
            var monthlyData = new
            {
                Labels = new List<string>(),
                Jobs = new List<int>(),
                Internship = new List<int>(),
                Users = new List<int>()
            };

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
        -- Jobs data
        SELECT 
            FORMAT(CreatedDate, 'MMM') AS Month,
            COUNT(*) AS JobCount
        FROM Jobs
        WHERE YEAR(CreatedDate) = YEAR(GETDATE())
        GROUP BY FORMAT(CreatedDate, 'MMM')
        ORDER BY MIN(MONTH(CreatedDate));

        -- Internship data
        SELECT 
            FORMAT(CreatedDate, 'MMM') AS Month,
            COUNT(*) AS InternshipCount
        FROM Internship
        WHERE YEAR(CreatedDate) = YEAR(GETDATE())
        GROUP BY FORMAT(CreatedDate, 'MMM')
        ORDER BY MIN(MONTH(CreatedDate));

        -- Users data
        SELECT 
            FORMAT(CreatedDate, 'MMM') AS Month,
            COUNT(*) AS UserCount
        FROM Users
        WHERE YEAR(CreatedDate) = YEAR(GETDATE())
        GROUP BY FORMAT(CreatedDate, 'MMM')
        ORDER BY MIN(MONTH(CreatedDate));
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                var jobsData = new Dictionary<string, int>();
                var internshipData = new Dictionary<string, int>();
                var usersData = new Dictionary<string, int>();

                // First result set: Jobs
                while (reader.Read())
                {
                    string month = reader["Month"].ToString();
                    jobsData[month] = Convert.ToInt32(reader["JobCount"]);
                }

                // Move to second result set: Internship
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        string month = reader["Month"].ToString();
                        internshipData[month] = Convert.ToInt32(reader["InternshipCount"]);
                    }
                }

                // Move to third result set: Users
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        string month = reader["Month"].ToString();
                        usersData[month] = Convert.ToInt32(reader["UserCount"]);
                    }
                }

                // Collect all distinct months from all data sources
                var allMonths = jobsData.Keys
                    .Union(internshipData.Keys)
                    .Union(usersData.Keys)
                    .Distinct()
                    .OrderBy(m => DateTime.ParseExact(m, "MMM", null))
                    .ToList();

                monthlyData.Labels.AddRange(allMonths);

                foreach (var month in allMonths)
                {
                    monthlyData.Jobs.Add(jobsData.ContainsKey(month) ? jobsData[month] : 0);
                    monthlyData.Internship.Add(internshipData.ContainsKey(month) ? internshipData[month] : 0);
                    monthlyData.Users.Add(usersData.ContainsKey(month) ? usersData[month] : 0);
                }
            }

            return Json(monthlyData, JsonRequestBehavior.AllowGet);
        }
    }
 }