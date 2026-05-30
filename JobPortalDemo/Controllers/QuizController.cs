using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace JobPortalDemo.Controllers
{
    public class QuizController : Controller
    {
        private string connectionString = "Data Source=MANISH15\\SQLEXPRESS;Initial Catalog=jobportal;Integrated Security=True;";

        // -------------------- Add QuizType --------------------
        public ActionResult AddQuizType()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddQuizType(FormCollection form)
        {
            string name = form["Name"];

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO QuizType (Name) VALUES (@Name)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ViewBag.Message = "Quiz Type added successfully!";
            return View();
        }

        // -------------------- Add Topic --------------------
        public ActionResult AddTopic()
        {
            ViewBag.QuizTypes = GetQuizTypes();
            return View();
        }

        [HttpPost]
        public ActionResult AddTopic(FormCollection form)
        {
            string name = form["Name"];
            int quizTypeId = int.Parse(form["QuizTypeId"]);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Topic (Name, QuizTypeId) VALUES (@Name, @QuizTypeId)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@QuizTypeId", quizTypeId);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ViewBag.QuizTypes = GetQuizTypes();
            ViewBag.Message = "Topic added successfully!";
            return View();
        }

        private SelectList GetQuizTypes()
        {
            List<SelectListItem> quizTypes = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT QuizTypeId, Name FROM QuizType";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    quizTypes.Add(new SelectListItem
                    {
                        Value = rdr["QuizTypeId"].ToString(),
                        Text = rdr["Name"].ToString()
                    });
                }
            }

            return new SelectList(quizTypes, "Value", "Text");
        }

        // -------------------- Add Question --------------------
        public ActionResult AddQuestion()
        {
            ViewBag.Topics = GetTopics();  // will show QuizType - Topic name
            return View();
        }

        [HttpPost]
        public ActionResult AddQuestion(FormCollection form)
        {
            int topicId = int.Parse(form["TopicId"]);
            string questionText = form["QuestionText"];
            string optionA = form["OptionA"];
            string optionB = form["OptionB"];
            string optionC = form["OptionC"];
            string optionD = form["OptionD"];
            string correctOption = form["CorrectOption"];

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Question 
                    (TopicId, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption) 
                    VALUES (@TopicId, @QuestionText, @OptionA, @OptionB, @OptionC, @OptionD, @CorrectOption)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TopicId", topicId);
                cmd.Parameters.AddWithValue("@QuestionText", questionText);
                cmd.Parameters.AddWithValue("@OptionA", optionA);
                cmd.Parameters.AddWithValue("@OptionB", optionB);
                cmd.Parameters.AddWithValue("@OptionC", optionC);
                cmd.Parameters.AddWithValue("@OptionD", optionD);
                cmd.Parameters.AddWithValue("@CorrectOption", correctOption);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ViewBag.Topics = GetTopics();
            ViewBag.Message = "Question added successfully!";
            return View();
        }

        private SelectList GetTopics()
        {
            List<SelectListItem> topics = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT t.TopicId, qt.Name + ' - ' + t.Name AS DisplayName
                    FROM Topic t
                    INNER JOIN QuizType qt ON t.QuizTypeId = qt.QuizTypeId";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    topics.Add(new SelectListItem
                    {
                        Value = rdr["TopicId"].ToString(),
                        Text = rdr["DisplayName"].ToString()
                    });
                }
            }

            return new SelectList(topics, "Value", "Text");
        }
        public ActionResult NumericalTopics()
        {
            if (Session["Email"] == null)
            {
                // Redirect to login if not authenticated
                return RedirectToAction("Login", "Home");
            }
            List<Dictionary<string, object>> topics = new List<Dictionary<string, object>>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Modify query to filter only topics related to "Numerical" category
                string query = "SELECT t.TopicId, t.Name AS TopicName, qt.Name AS CategoryName " +
                               "FROM Topic t " +
                               "JOIN QuizType qt ON t.QuizTypeId = qt.QuizTypeId " +
                               "WHERE qt.Name = 'Numerical'"; // Filter by Numerical category

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    topics.Add(new Dictionary<string, object>
            {
                { "TopicId", reader["TopicId"] },
                { "TopicName", reader["TopicName"] },
                { "CategoryName", reader["CategoryName"] }
            });
                }
            }

            ViewBag.Topics = topics;
            return View();
        }

        public ActionResult NumericalQuestion(int topicId)
        {
            if (topicId == 0)
            {
                return RedirectToAction("NumericalTopics");  // Redirect to topic page if invalid
            }
            List<Dictionary<string, object>> questions = new List<Dictionary<string, object>>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT QuestionId, QuestionText, OptionA, OptionB, OptionC, OptionD FROM Question WHERE TopicId = @TopicId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TopicId", topicId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var question = new Dictionary<string, object>
            {
                { "QuestionId", reader["QuestionId"] },
                { "QuestionText", reader["QuestionText"] },
                { "OptionA", reader["OptionA"] },
                { "OptionB", reader["OptionB"] },
                { "OptionC", reader["OptionC"] },
                { "OptionD", reader["OptionD"] }
            };
                    questions.Add(question);
                }
            }

            ViewBag.Questions = questions;
            return View("NumericalQuestion");

        }
        //Verbal Ability Quiz start
        public ActionResult VerbalTopics()
        {
            if (Session["Email"] == null)
            {
                // Redirect to login if not authenticated
                return RedirectToAction("Login", "Home");
            }

            List<Dictionary<string, object>> topics = new List<Dictionary<string, object>>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Modify query to filter only topics related to "Numerical" category
                string query = "SELECT t.TopicId, t.Name AS TopicName, qt.Name AS CategoryName " +
                               "FROM Topic t " +
                               "JOIN QuizType qt ON t.QuizTypeId = qt.QuizTypeId " +
                               "WHERE qt.Name = 'Verbal'"; // Filter by Numerical category

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    topics.Add(new Dictionary<string, object>
            {
                { "TopicId", reader["TopicId"] },
                { "TopicName", reader["TopicName"] },
                { "CategoryName", reader["CategoryName"] }
            });
                }
            }

            ViewBag.Topics = topics;
            return View();
        }
        public ActionResult VerbalQuestions(int topicId)
        {
            if (topicId == 0)
            {
                return RedirectToAction("VerbalTopics"); // Redirect to verbal topics page if invalid
            }

            List<Dictionary<string, object>> questions = new List<Dictionary<string, object>>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT QuestionId, QuestionText, OptionA, OptionB, OptionC, OptionD FROM Question WHERE TopicId = @TopicId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TopicId", topicId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var question = new Dictionary<string, object>
            {
                { "QuestionId", reader["QuestionId"] },
                { "QuestionText", reader["QuestionText"] },
                { "OptionA", reader["OptionA"] },
                { "OptionB", reader["OptionB"] },
                { "OptionC", reader["OptionC"] },
                { "OptionD", reader["OptionD"] }
            };
                    questions.Add(question);
                }
            }

            ViewBag.Questions = questions;
            return View(); // This will render your quiz view properly
        }
        public ActionResult ReasoningTopics()
        {
            if (Session["Email"] == null)
            {
                // Redirect to login if not authenticated
                return RedirectToAction("Login", "Home");
            }
            List<Dictionary<string, object>> topics = new List<Dictionary<string, object>>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Modify query to filter only topics related to "Numerical" category
                string query = "SELECT t.TopicId, t.Name AS TopicName, qt.Name AS CategoryName " +
                               "FROM Topic t " +
                               "JOIN QuizType qt ON t.QuizTypeId = qt.QuizTypeId " +
                               "WHERE qt.Name = 'reasoning'"; // Filter by Numerical category

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    topics.Add(new Dictionary<string, object>
            {
                { "TopicId", reader["TopicId"] },
                { "TopicName", reader["TopicName"] },
                { "CategoryName", reader["CategoryName"] }
            });
                }
            }

            ViewBag.Topics = topics;
            return View();
        }
        public ActionResult ReasoningQuestions(int topicId)
        {
            if (topicId == 0)
            {
                return RedirectToAction("ReasoningTopics"); // Redirect to verbal topics page if invalid
            }

            List<Dictionary<string, object>> questions = new List<Dictionary<string, object>>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT QuestionId, QuestionText, OptionA, OptionB, OptionC, OptionD FROM Question WHERE TopicId = @TopicId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TopicId", topicId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var question = new Dictionary<string, object>
            {
                { "QuestionId", reader["QuestionId"] },
                { "QuestionText", reader["QuestionText"] },
                { "OptionA", reader["OptionA"] },
                { "OptionB", reader["OptionB"] },
                { "OptionC", reader["OptionC"] },
                { "OptionD", reader["OptionD"] }
            };
                    questions.Add(question);
                }
            }

            ViewBag.Questions = questions;
            return View();
        }
        //=====================Submit method================================
        [HttpPost]
        public ActionResult SubmitQuiz(FormCollection form)
        {
            

            var selectedAnswers = new Dictionary<int, string>();
            foreach (string key in form.AllKeys)
            {
                if (key.StartsWith("answers["))
                {
                    // Extract QuestionId from key like: answers[3]
                    int questionId = int.Parse(key.Substring(8, key.Length - 9));
                    string selectedOption = form[key];
                    selectedAnswers[questionId] = selectedOption;
                }
            }

            int correctCount = 0;
            int totalQuestions = selectedAnswers.Count;
            var resultList = new List<Tuple<int, string, string>>(); // (QuestionId, Selected, Correct)

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                foreach (var entry in selectedAnswers)
                {
                    string query = "SELECT CorrectOption FROM Question WHERE QuestionId = @QuestionId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@QuestionId", entry.Key);
                    var correctOption = cmd.ExecuteScalar()?.ToString();

                    if (correctOption != null && correctOption.Equals(entry.Value, StringComparison.OrdinalIgnoreCase))
                    {
                        correctCount++;
                    }

                    resultList.Add(Tuple.Create(entry.Key, entry.Value, correctOption));
                }
            }

            ViewBag.Total = totalQuestions;
            ViewBag.Correct = correctCount;
            ViewBag.Percentage = ((double)correctCount / totalQuestions) * 100;
            ViewBag.ResultList = resultList;

            return View("SubmitQuiz");
        }


    }
}
