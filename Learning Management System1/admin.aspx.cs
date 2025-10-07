using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Learning_Management_System1
{
    public partial class admin : System.Web.UI.Page
    {
        string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog = LMS1; Integrated Security = True";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudentDashboard();
            }
        }

        private void LoadStudentDashboard()
{
    lblAdmin.Text = "Emmanuel";

    using (SqlConnection con = new SqlConnection(cs))
    {
        con.Open();

        string studentCourse = "SELECT COUNT(*) FROM Course";
        using (SqlCommand courseCmd = new SqlCommand(studentCourse, con))
        {
            int courseCount = (int)courseCmd.ExecuteScalar();
                    lblCourses.Text = courseCount.ToString();
        }


                string studentCountQuery = "SELECT COUNT(*) FROM student";
        using (SqlCommand studentCmd = new SqlCommand(studentCountQuery, con))
        {
            int studentCount = (int)studentCmd.ExecuteScalar();
            lblStudents.Text = studentCount.ToString();
        }

        string teacherCountQuery = "SELECT COUNT(*) FROM teacher";
        using (SqlCommand teacherCmd = new SqlCommand(teacherCountQuery, con))
        {
            int teacherCount = (int)teacherCmd.ExecuteScalar();
            lblTeachers.Text = teacherCount.ToString();
        }


        string totalUserQuery = "SELECT (SELECT COUNT(*) FROM student) + (SELECT COUNT(*) FROM teacher)";
        using (SqlCommand totalUserCmd = new SqlCommand(totalUserQuery, con))
        {
            int totalUserCount = (int)totalUserCmd.ExecuteScalar();
            lblUsers.Text = totalUserCount.ToString();
        }
    }
}
    }
}