using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Learning_Management_System1
{
    public partial class teacher_det : System.Web.UI.Page
    {
        string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LMS1;Integrated Security=True";
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string fullname = txtName.Text;
            string email = txtEmail.Text;
            string TeacherSubject = ddlSubject.Text;
            string phoneNumber = txtPhone.Text;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO teacher (fullname, email, TeacherSubject, phoneNumber) VALUES (@fullname, @email, @TeacherSubject, @phoneNumber)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("fullname", fullname);
                    cmd.Parameters.AddWithValue("email", email);
                    cmd.Parameters.AddWithValue("TeacherSubject", TeacherSubject);
                    cmd.Parameters.AddWithValue("phoneNUmber", phoneNumber);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

         protected void btnReturn_Click(object sender, EventArgs e)
        {
            Response.Redirect("admin.aspx");
        }

    }
    }