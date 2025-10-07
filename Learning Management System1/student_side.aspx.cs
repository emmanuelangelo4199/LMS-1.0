using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Learning_Management_System1
{
    public partial class student_side : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudentDashboard();
            }

        }

        private void LoadStudentDashboard()
        {
            // Simulated student data
            lblStudentName.Text = "Emmanuel Kwame"; // Replace with Session or DB later
            lblCourses.Text = "4 Courses";
            lblAssignments.Text = "2 Submitted / 1 Pending";
            lblScores.Text = "Average: 85% (B+)";
            lblNotifications.Text = "3 New";
        }
    }
}