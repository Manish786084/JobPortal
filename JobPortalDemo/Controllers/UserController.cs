using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Xml.Linq;


namespace JobPortalDemo.Controllers
{
    public class UserController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MANISH15\\SQLEXPRESS;Initial Catalog=jobportal;Integrated Security=True;");
        // GET: Home :load event of index page
        // GET: User
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult JobList()
        {
            if (Session["Email"] == null)
            {
                // Redirect to login if not authenticated
                return RedirectToAction("Login", "Home");
            }
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Jobs ORDER BY jobid DESC";
                //string query = "SELECT * FROM Jobs";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            

            ViewBag.jobData = dt;
            return View();
        }


        public ActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Contact(string message, string name, string email, string subject)
        {
            string query = $"insert into Contact values('{message}','{name}','{email}','{subject}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int res = cmd.ExecuteNonQuery();
            con.Close();
            if (res > 0)
            {
                return Content("<script>alert('Message Send Successfully');location.href='/User/Contact'</script>");
            }
            else
            {
                return Content("<script>alert('Message Not Send');location.href='/User/Contact'</script>");
            }
        }
        public ActionResult Internship()
        {
            if (Session["Email"] == null)
            {
                // Redirect to login if not authenticated
                return RedirectToAction("Login", "Home");
            }
            DataTable dt = new DataTable();
           string query = "select * from internship order by Id desc";
           SqlCommand cmd = new SqlCommand(query, con);
           SqlDataAdapter da = new SqlDataAdapter(cmd);
           da.Fill(dt);
           ViewBag.InternshipData = dt;
            return View();
        }
        public ActionResult InternshipDetails(int id)
        {
               DataTable dt = new DataTable();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Internship WHERE Id = @Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            

            if (dt.Rows.Count > 0)
            {
                ViewBag.Internship = dt.Rows[0];
            }
            return View();
        }

        public ActionResult SingleBlog()
        {
            return View();
        }
        public ActionResult Element()
        {
            return View();
        }
        public ActionResult JobDetail()
        {
            return View();
        }
        public ActionResult ResumeUpload()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ResumeUpload(string FullName, string Email, HttpPostedFileBase ResumeFile)
        {
            if (ResumeFile != null && ResumeFile.ContentLength > 0)
            {
                string fileName = Path.GetFileName(ResumeFile.FileName);
                string path = Server.MapPath("~/Resumes/" + fileName);
                ResumeFile.SaveAs(path);

                // Save to database using ADO.NET
                
              
                    string query = "INSERT INTO Resumes (FullName, Email, FileName, FilePath) VALUES (@FullName, @Email, @FileName, @FilePath)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FullName", FullName);
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@FileName", fileName);
                    cmd.Parameters.AddWithValue("@FilePath", "/Resumes/" + fileName);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                

                ViewBag.Message = "Resume uploaded and saved successfully!";
            }
            else
            {
                ViewBag.Message = "Please select a resume file.";
            }

            return View();
        }
        public ActionResult NotesList()
        {
            if (Session["Email"] == null)
            {
                // Redirect to login if not authenticated
                return RedirectToAction("Login", "Home");
            }
            DataTable dt = GetAllNotes();  // Get notes from the database
            ViewBag.Notes = dt;  // Pass it to the view
            return View();
        }

        private DataTable GetAllNotes()
        {
            DataTable dt = new DataTable();
           
                string query = "SELECT * FROM Notes ORDER BY NoteId DESC"; // Adjust query as needed
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            
            return dt;
        }
        public ActionResult InterviewTopics()
        {
            if (Session["Email"] == null)
            {
                // Redirect to login if not authenticated
                return RedirectToAction("Login", "Home");
            }
            List<SelectListItem> sections = new List<SelectListItem>();
              string query = "SELECT Id, SectionName FROM InterviewSections";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    sections.Add(new SelectListItem
                    {
                        Value = rdr["Id"].ToString(),
                        Text = rdr["SectionName"].ToString()
                    });
                }
            

            ViewBag.Sections = sections;
            return View();
        }
        public ActionResult ShowQuestions(int sectionId)
        {
            List<Dictionary<string, string>> questions = new List<Dictionary<string, string>>();
            string sectionName = "";

            
                string query = @"
            SELECT q.Question, q.Answer, s.SectionName
            FROM InterviewQuestions q
            INNER JOIN InterviewSections s ON q.SectionId = s.Id
            WHERE q.SectionId = @SectionId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SectionId", sectionId);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    questions.Add(new Dictionary<string, string>
            {
                { "Question", rdr["Question"].ToString() },
                { "Answer", rdr["Answer"].ToString() }
            });
                    sectionName = rdr["SectionName"].ToString();
                }
            

            ViewBag.Questions = questions;
            ViewBag.SectionName = sectionName;

            return View();
        }
    }
}