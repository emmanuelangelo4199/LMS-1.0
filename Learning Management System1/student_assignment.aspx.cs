using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Learning_Management_System1
{
    public partial class student_assignment : System.Web.UI.Page
    {
        string connS = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LMS1;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in and is a student
                if (!IsUserLoggedIn() || !IsStudent())
                {
                    Response.Redirect("~/student_assignment.aspx"); // Redirect to your login page
                    return;
                }

                LoadAssignmentQuestions();
            }
        }

        private void LoadAssignmentQuestions()
        {
            try
            {
                int assignmentId = GetAssignmentId(); // Get from query string or session
                int studentId = GetCurrentUserId();

                // Check if student has already submitted this assignment
                if (HasStudentSubmitted(assignmentId, studentId))
                {
                    LoadSubmittedResponses(assignmentId, studentId);
                    btnSubmitAnswers.Enabled = false;
                    btnSubmitAnswers.Text = "Already Submitted";
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connS))
                {
                    // Get assignment details with teacher info
                    string assignmentQuery = @"
                        SELECT a.Title, a.Description, a.DueDate, l.userName as admin
                        FROM Assignments a
                        INNER JOIN LMS1 l ON a.AdminId = l.id
                        WHERE a.AssignmentId = @AssignmentId AND a.IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(assignmentQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblAssignmentTitle.Text = reader["Title"].ToString();
                                // You can add more assignment details here if needed
                            }
                            else
                            {
                                ShowMessage("Assignment not found or not active.", "error");
                                return;
                            }
                        }
                    }

                    // Get questions
                    string questionsQuery = @"
                        SELECT QuestionId, QuestionText, QuestionType, Options, Guidelines, Points, QuestionOrder
                        FROM Questions 
                        WHERE AssignmentId = @AssignmentId 
                        ORDER BY QuestionOrder, QuestionId";

                    using (SqlCommand cmd = new SqlCommand(questionsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            rptQuestions.DataSource = dt;
                            rptQuestions.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading questions: " + ex.Message, "error");
            }
        }

        private bool HasStudentSubmitted(int assignmentId, int studentId)
        {
            using (SqlConnection conn = new SqlConnection(connS))
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM AssignmentSubmissions 
                    WHERE AssignmentId = @AssignmentId AND StudentId = @StudentId AND IsCompleted = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        private void LoadSubmittedResponses(int assignmentId, int studentId)
        {
            // Load and display previously submitted responses
            // This would make the form read-only and show submitted answers
        }

        protected void rptQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView drv = (DataRowView)e.Item.DataItem;
                string questionType = drv["QuestionType"].ToString();
                string options = drv["Options"].ToString();

                // Handle Multiple Choice Questions
                if (questionType == "mcq")
                {
                    RadioButtonList rblOptions = (RadioButtonList)e.Item.FindControl("rblOptions");
                    if (rblOptions != null && !string.IsNullOrEmpty(options))
                    {
                        string[] optionArray = options.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string option in optionArray)
                        {
                            rblOptions.Items.Add(new ListItem(option.Trim(), option.Trim()));
                        }
                    }
                }
            }
        }

        protected void btnSubmitAnswers_Click(object sender, EventArgs e)
        {
            try
            {
                int studentId = GetCurrentUserId();
                int assignmentId = GetAssignmentId();
                bool allAnswersSubmitted = true;
                int totalScore = 0;
                int maxScore = 0;

                foreach (RepeaterItem item in rptQuestions.Items)
                {
                    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                    {
                        HiddenField hdnQuestionId = (HiddenField)item.FindControl("hdnQuestionId");
                        int questionId = Convert.ToInt32(hdnQuestionId.Value);
                        string response = string.Empty;

                        // Get question type and response based on control type
                        string questionType = GetQuestionType(questionId);

                        switch (questionType.ToLower())
                        {
                            case "mcq":
                                RadioButtonList rblOptions = (RadioButtonList)item.FindControl("rblOptions");
                                response = rblOptions.SelectedValue;
                                break;

                            case "truefalse":
                                RadioButtonList rblTrueFalse = (RadioButtonList)item.FindControl("rblTrueFalse");
                                response = rblTrueFalse.SelectedValue;
                                break;

                            case "fillin":
                                TextBox txtFillAnswer = (TextBox)item.FindControl("txtFillAnswer");
                                response = txtFillAnswer.Text.Trim();
                                break;

                            case "essay":
                                TextBox txtEssayAnswer = (TextBox)item.FindControl("txtEssayAnswer");
                                response = txtEssayAnswer.Text.Trim();
                                break;
                        }

                        // Save response to database
                        if (!string.IsNullOrEmpty(response))
                        {
                            var grading = AutoGradeResponse(questionId, response);
                            SaveStudentResponse(questionId, studentId, response, grading.score, grading.isCorrect);
                            totalScore += grading.score;
                        }
                        else
                        {
                            allAnswersSubmitted = false;
                        }
                        maxScore += GetQuestionPoints(questionId);
                    }
                }

                if (allAnswersSubmitted)
                {
                    // Create assignment submission record
                    CreateAssignmentSubmission(assignmentId, studentId, totalScore, maxScore);

                    ShowMessage("Assignment submitted successfully!", "success");
                    btnSubmitAnswers.Enabled = false;
                    btnSubmitAnswers.Text = "Submitted";
                }
                else
                {
                    ShowMessage("Please answer all questions before submitting.", "warning");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error submitting answers: " + ex.Message, "error");
            }
        }

        private void SaveStudentResponse(int questionId, int studentId, string response, int score, bool isCorrect)
        {
            using (SqlConnection conn = new SqlConnection(connS))
            {
                string query = @"
                    INSERT INTO StudentResponses (QuestionId, StudentId, Response, SubmittedDate, Score, IsCorrect)
                    VALUES (@QuestionId, @StudentId, @Response, GETDATE(), @Score, @IsCorrect)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@QuestionId", questionId);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@Response", response);
                    cmd.Parameters.AddWithValue("@Score", score);
                    cmd.Parameters.AddWithValue("@IsCorrect", isCorrect);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void CreateAssignmentSubmission(int assignmentId, int studentId, int totalScore, int maxScore)
        {
            using (SqlConnection conn = new SqlConnection(connS))
            {
                string query = @"
                    INSERT INTO AssignmentSubmissions (AssignmentId, StudentId, SubmittedDate, TotalScore, MaxScore, IsCompleted)
                    VALUES (@AssignmentId, @StudentId, GETDATE(), @TotalScore, @MaxScore, 1)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@TotalScore", totalScore);
                    cmd.Parameters.AddWithValue("@MaxScore", maxScore);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private (int score, bool isCorrect) AutoGradeResponse(int questionId, string response)
        {
            using (SqlConnection conn = new SqlConnection(connS))
            {
                string query = "SELECT QuestionType, CorrectAnswer, Points FROM Questions WHERE QuestionId = @QuestionId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@QuestionId", questionId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string questionType = reader["QuestionType"].ToString();
                            string correctAnswer = reader["CorrectAnswer"]?.ToString();
                            int points = Convert.ToInt32(reader["Points"]);

                            // Auto-grade objective questions
                            if (questionType != "essay" && !string.IsNullOrEmpty(correctAnswer))
                            {
                                bool isCorrect = string.Equals(response.Trim(), correctAnswer.Trim(), StringComparison.OrdinalIgnoreCase);
                                return (isCorrect ? points : 0, isCorrect);
                            }

                            // Essay questions need manual grading
                            return (0, false);
                        }
                    }
                }
            }
            return (0, false);
        }

        private int GetQuestionPoints(int questionId)
        {
            using (SqlConnection conn = new SqlConnection(connS))
            {
                string query = "SELECT Points FROM Questions WHERE QuestionId = @QuestionId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@QuestionId", questionId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 1;
                }
            }
        }

        private string GetQuestionType(int questionId)
        {
            using (SqlConnection conn = new SqlConnection(connS))
            {
                string query = "SELECT QuestionType FROM Questions WHERE QuestionId = @QuestionId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@QuestionId", questionId);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : string.Empty;
                }
            }
        }

        protected string GetQuestionTypeDisplay(string questionType)
        {
            switch (questionType.ToLower())
            {
                case "mcq": return "Multiple Choice";
                case "truefalse": return "True/False";
                case "fillin": return "Fill in the Blank";
                case "essay": return "Essay";
                default: return questionType;
            }
        }

        private int GetAssignmentId()
        {
            // Get from query string
            if (Request.QueryString["assignmentId"] != null)
            {
                int assignmentId;
                if (int.TryParse(Request.QueryString["assignmentId"], out assignmentId))
                {
                    return assignmentId;
                }
            }

            // If no assignment ID provided, redirect to assignment list
            Response.Redirect("~/AssignmentList.aspx");
            return 0;
        }

        // Helper methods for LMS1 integration
        private bool IsUserLoggedIn()
        {
            return Session["id"] != null && Session["role"] != null;
        }

        private bool IsStudent()
        {
            return Session["role"] != null && Session["role"].ToString().ToLower() == "student";
        }

        private int GetCurrentUserId()
        {
            if (Session["id"] != null)
            {
                return Convert.ToInt32(Session["id"]);
            }
            throw new Exception("User not logged in");
        }

        private string GetCurrentUserName()
        {
            return Session["userName"]?.ToString() ?? "Unknown User";
        }

        private void ShowMessage(string message, string type)
        {
            string alertClass = type == "success" ? "alert-success" :
                               type == "warning" ? "alert-warning" : "alert-danger";

            string script = $@"
                <script type='text/javascript'>
                    setTimeout(function() {{
                        var alertDiv = document.createElement('div');
                        alertDiv.className = 'alert {alertClass}';
                        alertDiv.style.cssText = 'position:fixed;top:20px;right:20px;z-index:9999;padding:15px;border-radius:5px;max-width:400px;';
                        alertDiv.innerHTML = '{message}';
                        document.body.appendChild(alertDiv);
                        
                        setTimeout(function() {{
                            if(document.body.contains(alertDiv)) {{
                                document.body.removeChild(alertDiv);
                            }}
                        }}, 4000);
                    }}, 100);
                </script>";

            ClientScript.RegisterStartupScript(this.GetType(), "ShowMessage", script);
        }

        
        }

    }