using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace Learning_Management_System1
{
    public partial class Course : System.Web.UI.Page
    {
        string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LMS1;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAddCourse_Click(object sender, EventArgs e)
        {
            string courseName = txtCourseName.Text;
            string courseCode = txtCourseCode.Text;
            string description = txtCourseDesc.Text;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO Course (CourseName, CourseCode, Description) VALUES (@CourseName, @CourseCode, @Description)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseName", courseName);
                    cmd.Parameters.AddWithValue("@CourseCode", courseCode);
                    cmd.Parameters.AddWithValue("@Description", description);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}