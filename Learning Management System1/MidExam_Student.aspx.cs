using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Linq;
using System.Collections.Generic; 
namespace Learning_Management_System1
{
    public partial class MidExam_Student : System.Web.UI.Page
    {
        private string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LMS1;Integrated Security=True";
        private int StudentId = 1; // This should be set based on logged-in user session

       protected void Page_Load(object sender, EventArgs e)
{
    if (Session["userId"] != null)
    {
        StudentId = Convert.ToInt32(Session["userId"]);
    }

    // Always reload questions if an exam is selected
    if (ViewState["ExamID"] != null)
    {
        int examId = (int)ViewState["ExamID"];
        LoadQuestions(examId); // <-- Always call this!
    }

    if (!IsPostBack)
    {
        LoadExams();
        examSection.Visible = false;
        resultsSection.Visible = false;
        resultBox.Visible = false;
    }
}

        // Load all available exams
        private void LoadExams()
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "SELECT ExamID, Title, CourseCode, TotalMarks FROM MidExam";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvExams.DataSource = dt;
                gvExams.DataBind();
            }
        }

        // When student selects "Take Exam"
        protected void gvExams_SelectedIndexChanged(object sender, EventArgs e)
        {
            int examId = Convert.ToInt32(gvExams.SelectedDataKey.Value);
            ViewState["ExamID"] = examId;  // keep selected exam

            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();

                // Load exam details
                SqlCommand cmdExam = new SqlCommand("SELECT Title, CourseCode FROM MidExam WHERE ExamID=@ExamID", conn);
                cmdExam.Parameters.AddWithValue("@ExamID", examId);
                SqlDataReader dr = cmdExam.ExecuteReader();
                if (dr.Read())
                {
                    lblExamTitle.Text = dr["Title"].ToString();
                    lblCourseCode.Text = dr["CourseCode"].ToString();
                }
                dr.Close();

                // Load exam questions
                SqlCommand cmdQ = new SqlCommand("SELECT QuestionID, QuestionText, QuestionType, Options FROM ExamQuestions WHERE ExamID = @ExamID", conn);
        
                cmdQ.Parameters.AddWithValue("@ExamID", examId);
                SqlDataReader qdr = cmdQ.ExecuteReader();

                phQuestions.Controls.Clear();

                while (qdr.Read())
                {
                    string qText = qdr["QuestionText"].ToString();
                    string qType = qdr["QuestionType"].ToString();
                    string options = qdr["Options"].ToString();
                    int qId = Convert.ToInt32(qdr["QuestionID"]);

                    Panel qPanel = new Panel { CssClass = "question-block" };

                    Label lbl = new Label { Text = qText, CssClass = "question-text" };
                    qPanel.Controls.Add(lbl);

                    if (qType == "MCQ" || qType == "TrueFalse")
                    {
                        RadioButtonList rbl = new RadioButtonList { ID = "" + qId };
                        foreach (string opt in options.Split(','))
                        {
                            rbl.Items.Add(new ListItem(opt.Trim(), opt.Trim()));
                        }
                        qPanel.Controls.Add(rbl);
                    }
                    else if (qType == "FillIn")
                    {
                        TextBox txt = new TextBox { ID = "" + qId, CssClass = "input" };
                        qPanel.Controls.Add(txt);
                    }
                    else if (qType == "Essay")
                    {
                        TextBox txt = new TextBox
                        {
                            ID = "" + qId,
                            CssClass = "input",
                            TextMode = TextBoxMode.MultiLine,
                            Rows = 4
                        };
                        qPanel.Controls.Add(txt);
                    }

                    phQuestions.Controls.Add(qPanel);
                }
            }

            examSection.Visible = true;
            resultsSection.Visible = false;
        }



        private void LoadExamDetails(int examId)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "SELECT Title, CourseCode FROM MidExam WHERE ExamID=@ExamID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ExamID", examId);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblExamTitle.Text = reader["Title"].ToString();
                    lblCourseCode.Text = reader["CourseCode"].ToString();
                }
            }
        }

        private void LoadQuestions(int examId)
        {
            phQuestions.Controls.Clear();

            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "SELECT QuestionID, QuestionText, QuestionType, Options FROM ExamQuestions WHERE ExamID=@ExamID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ExamID", examId);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Panel panel = new Panel { CssClass = "question-block" };

                    Label lbl = new Label
                    {
                        Text = reader["QuestionText"].ToString(),
                        CssClass = "question-text"
                    };
                    panel.Controls.Add(lbl);
                    panel.Controls.Add(new Literal { Text = "<br/>" });

                    string qType = reader["QuestionType"].ToString();
                    string qId = reader["QuestionID"].ToString();

                    if (qType.Equals("MCQ", StringComparison.OrdinalIgnoreCase) ||
                        qType.Equals("TrueFalse", StringComparison.OrdinalIgnoreCase))
                    {
                        RadioButtonList rbl = new RadioButtonList();
                        rbl.ID = "" + qId;
                        rbl.RepeatDirection = RepeatDirection.Vertical;

                        string[] options = reader["Options"].ToString().Split(',');
                        foreach (string opt in options)
                        {
                            if (!string.IsNullOrWhiteSpace(opt))
                                rbl.Items.Add(new ListItem(opt.Trim()));
                        }
                        panel.Controls.Add(rbl);
                    }
                    else if (qType.Equals("FillIn", StringComparison.OrdinalIgnoreCase))
                    {
                        TextBox txtFill = new TextBox
                        {
                            ID = "" + qId,
                            Width = 400
                        };
                        panel.Controls.Add(txtFill);
                    }
                    else if (qType.Equals("Essay", StringComparison.OrdinalIgnoreCase))
                    {
                        TextBox txt = new TextBox
                        {
                            ID = "" + qId,
                            TextMode = TextBoxMode.MultiLine,
                            Width = 500,
                            Height = 120
                        };
                        panel.Controls.Add(txt);
                    }

                    phQuestions.Controls.Add(panel);
                }
            }
        }

        protected void btnSubmitExam_Click(object sender, EventArgs e)
        {
            if (ViewState["ExamID"] == null) return;
            int examId = (int)ViewState["ExamID"];

            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();

               try
{
    foreach (Control ctrl in phQuestions.Controls)
                        {
                            if (ctrl is Panel panel)
                            {
                                foreach (Control inner in panel.Controls)
                                {
                                    if (inner is RadioButtonList rbl)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"RadioButtonList ID: {rbl.ID}, Selected: {rbl.SelectedValue}");
                                    }
                                }
                            }
                        }
    foreach (Control ctrl in phQuestions.Controls)
                    {
                        if (ctrl is Panel panel)
                        {

                            foreach (Control inner in panel.Controls)
                            {
                                if (inner is RadioButtonList rbl && rbl.SelectedItem != null)
                                {
                                    int qId = int.Parse(rbl.ID);
                                    string ans = rbl.SelectedValue;
                                    int score = CheckMCQAnswer(conn, qId, ans);

                                    SaveAnswer(conn, StudentId, examId, qId, ans, score);
                                }
                                else if (inner is TextBox txt)
                                {
                                    int qId = int.Parse(txt.ID.Replace("", ""));
                                    string ans = txt.Text;

                                    SaveAnswer(conn, StudentId, examId, qId, ans, null);
                                }
                            }
                        }
                    }
}
catch (Exception ex)
{
    lblResultSummary.Text = "Error: " + ex.Message;
                   // return;
}
            }

            ShowResults(examId);
        }

        private int CheckMCQAnswer(SqlConnection conn, int questionId, string studentAnswer)
        {
            string query = "SELECT CorrectAnswer FROM ExamQuestions WHERE QuestionID=@QuestionID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@QuestionID", questionId);

            object correct = cmd.ExecuteScalar();
            if (correct != null && studentAnswer.Trim().Equals(correct.ToString().Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return 1; 
            }
            return 0; 
        }

        private void SaveAnswer(SqlConnection conn, int studentId, int examId, int questionId, string answer, int? score)
        {
            string query = "INSERT INTO StudentAnswers (StudentID, ExamID, QuestionID, AnswerText, Score) " +
                           "VALUES (@StudentID, @ExamID, @QuestionID, @AnswerText, @Score)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", studentId);
            cmd.Parameters.AddWithValue("@ExamID", examId);
            cmd.Parameters.AddWithValue("@QuestionID", questionId);
            cmd.Parameters.AddWithValue("@AnswerText", answer);
            if (score.HasValue)
                cmd.Parameters.AddWithValue("@Score", score.Value);
            else
                cmd.Parameters.AddWithValue("@Score", DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        private void ShowResults(int examId)
        {
            int totalScore = 0;
                int totalAnswered = 0;
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();

                string query = @"SELECT q.QuestionText, a.AnswerText, a.Score
                                 FROM StudentAnswers a
                                 INNER JOIN ExamQuestions q ON a.QuestionID = q.QuestionID
                                 WHERE a.StudentID=@StudentID AND a.ExamID=@ExamID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StudentID", StudentId);
                cmd.Parameters.AddWithValue("@ExamID", examId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvResults.DataSource = dt;
                gvResults.DataBind();

                foreach (DataRow row in dt.Rows)
                {
                    if (row["Score"] != DBNull.Value)
                    {
                        totalScore += Convert.ToInt32(row["Score"]);
                        totalAnswered++;
                    }
                }

                lblResultSummary.Text = $"You scored {totalScore} out of {totalAnswered} (Essays excluded, pending manual grading)";
                resultBox.Visible = true;
                resultsSection.Visible = true;
                examSection.Visible = false;

                
                // foreach (DataRow row in dt.Rows)
                // {
                //     if (row["Score"] != DBNull.Value)
                //     {
                //         totalScore += Convert.ToInt32(row["Score"]);
                //         totalAnswered++;
                //     }
                // }

                // lblResultSummary.Text = $"You scored {totalScore} out of {totalAnswered} (Essays excluded, pending manual grading)";
                // resultBox.Visible = true;
                // resultsSection.Visible = true;
                // examSection.Visible = false;

            }
        }
    }
}
