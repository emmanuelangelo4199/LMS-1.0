using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Learning_Management_System1
{
    public partial class submission : System.Web.UI.Page
    {
        string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LMS1;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadQuizSubmissions();
            }
        }

        private void LoadQuizSubmissions()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT 
                                    sa.StudentID,
                                    s.fullname AS StudentName,
                                    sa.ExamID,
                                    sa.Score,
                                    sa.SubmittedAt
                                FROM StudentAnswers sa
                                INNER JOIN student s ON sa.StudentID = s.id
                                ORDER BY sa.SubmittedAt DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvQuizSubmissions.DataSource = dt;
                    gvQuizSubmissions.DataBind();

                    lblTotalSubmissions.Text = dt.Rows.Count.ToString();
                }
            }
        }
    }
}