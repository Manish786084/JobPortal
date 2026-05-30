using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace JobPortalDemo.Controllers
{

    
    public class HomeController : Controller
    {
        //SqlConnection con = new SqlConnection("Data Source=MANISH15\\SQLEXPRESS;Initial Catalog=jobportal;Integrated Security=True;");
        // GET: Home
        private string connectionString = "Data Source=MANISH15\\SQLEXPRESS;Initial Catalog=jobportal;Integrated Security=True;";

        //quize type


        //public ActionResult Index()
        //{
        //    List<QuizType> quizTypes = GetQuizTypes();
        //    ViewBag.QuizTypes = quizTypes;  // Passing the data to the view (layout)
        //    return View();
        //}
        //private List<QuizType> GetQuizTypes()
        //{
        //    List<QuizType> quizTypes = new List<QuizType>();
        //    using (SqlConnection con = new SqlConnection(connectionString))
        //    {
        //        string query = "SELECT QuizTypeId, Name FROM QuizType";
        //        SqlCommand cmd = new SqlCommand(query, con);
        //        con.Open();
        //        SqlDataReader rdr = cmd.ExecuteReader();
        //        while (rdr.Read())
        //        {
        //            quizTypes.Add(new QuizType
        //            {
        //                QuizTypeId = (int)rdr["QuizTypeId"],
        //                Name = rdr["Name"].ToString()
        //            });
        //        }
        //    }
        //    return quizTypes;
        //}
        public ActionResult Index()
        {
            return View();
        }
        //quize type end
        public ActionResult About()
        {
            return View();
        }
       
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost] // This method handles form submission
        public ActionResult Register(string fullName, string userName, string Email, string PasswordHash, string confirmPassword, string phoneNumber, string Address, DateTime DateOfBirth, HttpPostedFileBase ProfileImage)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                // Phone number validation (only digits, 10 to 15 characters)
                if (!Regex.IsMatch(phoneNumber, @"^\d{10,15}$"))
                {
                    con.Close();
                    return Content("<script>alert('Invalid phone number. Please enter only digits (10–15 characters).');location.href='/Home/Register'</script>");
                }
                if (PasswordHash != confirmPassword)
                {
                    con.Close();
                    return Content("<script>alert('Password and Confirm Password do not match.');location.href='/Home/Register'</script>");
                }

                // Check if the username already exists
                string checkUsernameQuery = "SELECT COUNT(*) FROM Users WHERE UserName = @UserName";
                using (SqlCommand checkUserCmd = new SqlCommand(checkUsernameQuery, con))
                {
                    checkUserCmd.Parameters.AddWithValue("@UserName", userName);
                    int userCount = (int)checkUserCmd.ExecuteScalar();

                    if (userCount > 0)
                    {
                        con.Close();
                        return Content("<script>alert('Username already taken. Please choose a different one.');location.href='/Home/Register'</script>");
                    }
                }

                // Check if the email already exists
                string checkEmailQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                using (SqlCommand checkEmailCmd = new SqlCommand(checkEmailQuery, con))
                {
                    checkEmailCmd.Parameters.AddWithValue("@Email", Email);
                    int emailCount = (int)checkEmailCmd.ExecuteScalar();

                    if (emailCount > 0)
                    {
                        con.Close();
                        return Content("<script>alert('Email already registered. Please use a different email.');location.href='/Home/Register'</script>");
                    }
                }

                // Save the Profile Image if it's provided
                string profileImagePath = "/assets/img/default-profile.png";  // Default image path if no image is uploaded
                if (ProfileImage != null && ProfileImage.ContentLength > 0)
                {
                    // Generate a unique filename for the profile image
                    string fileExtension = Path.GetExtension(ProfileImage.FileName);
                    string fileName = Guid.NewGuid().ToString() + fileExtension;
                    string savePath = Server.MapPath("~/Content/ProfileImages/") + fileName;

                    // Save the image to the server
                    ProfileImage.SaveAs(savePath);

                    // Update profile image path
                    profileImagePath = "~/Content/ProfileImages" + fileName;
                }

                // Proceed with registration and include ProfileImagePath
                string insertQuery = "INSERT INTO Users (FullName, UserName, Email, PasswordHash, PhoneNumber, Address, DateOfBirth, ProfileImagePath) " +
                                     "VALUES (@FullName, @UserName, @Email, @PasswordHash, @PhoneNumber, @Address, @DateOfBirth, @ProfileImagePath)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@PasswordHash", PasswordHash);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    cmd.Parameters.AddWithValue("@Address", Address);
                    cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    cmd.Parameters.AddWithValue("@ProfileImagePath", profileImagePath); // Add the profile image path

                    int res = cmd.ExecuteNonQuery();
                    con.Close();

                    if (res > 0)
                    {
                        return Content("<script>alert('Registered Successfully');location.href='/Home/Index'</script>");
                    }
                    else
                    {
                        return Content("<script>alert('Registration Not Successful');location.href='/Home/Register'</script>");
                    }
                }
            }
        }

        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string Email, string Password, string UserType)
        {
            string defaultAdminEmail = "admin@jobportal.com";
            string defaultAdminPassword = "Admin@123"; // Note: Use hashing in production!

            // Validate Admin login with selected UserType
            if (Email == defaultAdminEmail && Password == defaultAdminPassword)
            {
                if (UserType == "Admin")
                {
                    Session["Email"] = Email;
                    Session["UserType"] = "Admin";
                    return RedirectToAction("Dashboard", "Admin");
                }
                else
                {
                    return Content("<script>alert('You must select Admin as User Type to login as Admin.');location.href='/Home/Login'</script>");
                }
            }

            // For normal user login
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT UserName, FullName, ProfileImagePath, DateOfBirth, Address FROM Users WHERE Email = @Email AND PasswordHash = @PasswordHash";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@PasswordHash", Password); // Hash password in production

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();
                        // Fetch user details
                        string userName = reader["UserName"].ToString();
                        string fullName = reader["FullName"].ToString();
                        string profileImagePath = reader["ProfileImagePath"].ToString();
                        DateTime dateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                        string address = reader["Address"].ToString();

                        // Store user session
                        Session["Email"] = Email;
                        Session["UserType"] = UserType;
                        Session["UserName"] = userName;
                        Session["FullName"] = fullName;
                        Session["ProfileImagePath"] = profileImagePath;
                        Session["DateOfBirth"] = dateOfBirth;
                        Session["Address"] = address;

                        // Redirect based on UserType
                        if (UserType == "Admin")
                        {
                            return Content("<script>alert('You are successfully logged in as Admin');location.href='/Admin/AdminDashboard'</script>");
                        }
                        else
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                    else
                    {
                        return Content("<script>alert('Invalid Credentials! Try Again');location.href='/Home/Login'</script>");
                    }
                }
            }
        }


        // Controller method where you fetch the user data
        public ActionResult UserProfile()
        {
            if (Session["Email"] == null)
            {
                return RedirectToAction("Login");
            }

            // Get the image filename from Session
            string profileImagePath = Session["ProfileImagePath"] as string;

            ViewBag.UserName = Session["UserName"];
            ViewBag.FullName = Session["FullName"];
            ViewBag.ProfileImagePath = profileImagePath; // Store only filename
            ViewBag.DateOfBirth = Convert.ToDateTime(Session["DateOfBirth"]).ToString("yyyy-MM-dd");
            ViewBag.Address = Session["Address"];

            return View();
        }
        public ActionResult Logout()
        {
            // Clear the session (remove user-specific data)
            Session.Clear();  // Clears all session data

            // Alternatively, you can use Session.Abandon() if you want to discard the entire session
            // Session.Abandon();

            // Redirect the user to the Home page or Login page after logout
            return RedirectToAction("Login", "Home");  // Redirect to Home page, you can change this to the login page if needed
        }

    }
}