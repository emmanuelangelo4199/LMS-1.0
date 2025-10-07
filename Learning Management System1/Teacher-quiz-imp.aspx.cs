using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace Learning_Management_System1
{
    public partial class Teacher_quiz_imp : System.Web.UI.Page
    {
        string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LMS1;Integrated Security=True";
        int examId = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["CurrentExamID"] != null)
                    examId = (int)Session["CurrentExamID"];
            }
        }

        protected void btnSaveExam_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "INSERT INTO MidExam (Title, CourseCode, Duration, TotalMarks) OUTPUT INSERTED.ExamID " +
                    "VALUES (@Title, @CourseCode, @Duration, @TotalMarks)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", txtExamTitle.Text);
                cmd.Parameters.AddWithValue("@CourseCode", txtCourseCode.Text);
                cmd.Parameters.AddWithValue("@Duration", txtDuration.Text);
                cmd.Parameters.AddWithValue("@TotalMarks", txtTotalMarks.Text);
                examId = (int)cmd.ExecuteScalar();
                Session["CurrentExamID"] = examId;
            }
        }

        protected void btnSaveQuestion_Click(object sender, EventArgs e)
        {
            if (Session["CurrentExamID"] == null)
                return;

            examId = (int)Session["CurrentExamID"];

            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "INSERT INTO ExamQuestions (ExamID, QuestionText, QuestionType, Options, CorrectAnswer, Guidelines) " +
                               "VALUES (@ExamID, @QuestionText, @QuestionType, @Options, @CorrectAnswer, @Guidelines)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ExamID", examId);
                cmd.Parameters.AddWithValue("@QuestionText", txtQuestionText.Text);
                cmd.Parameters.AddWithValue("@QuestionType", ddlQuestionType.SelectedValue);
                cmd.Parameters.AddWithValue("@Options", txtOptions.Text);
                cmd.Parameters.AddWithValue("@CorrectAnswer", txtCorrectAnswer.Text);
                cmd.Parameters.AddWithValue("@Guidelines", txtGuidelines.Text);
                cmd.ExecuteNonQuery();
            }
        }
    }
}