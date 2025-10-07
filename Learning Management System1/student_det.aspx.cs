using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace Learning_Management_System1
{
    public partial class student_det : System.Web.UI.Page
    {
        string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LMS1;Integrated Security=True";
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAddStudent_Click(object sender, EventArgs e)
        {
            string fullname = studentName.Text;
            string email = txtEmail.Text;
            string studentId = txtStudentId.Text;
            string course = txtCourse.Text;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO student (fullname, email, studentId, course) VALUES (@fullname, @email, @studentId, @course)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@fullname", fullname);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@studentId", studentId);
                    cmd.Parameters.AddWithValue("@course", course);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}