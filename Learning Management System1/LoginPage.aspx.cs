using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Learning_Management_System1
{
    public partial class LoginPage : System.Web.UI.Page
    {
        string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LMS1;Integrated Security=True";
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
           using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                SqlDataAdapter sdn = new SqlDataAdapter(" SELECT id, userName, role  from login where userName=@user and userPass=@pass ", conn);
                sdn.SelectCommand.Parameters.AddWithValue("@user", txtUsername.Text);
                sdn.SelectCommand.Parameters.AddWithValue("@pass", txtPassword.Text);
                DataTable dt = new DataTable();
                sdn.Fill(dt);


                if (dt.Rows.Count > 0) 
                {
                    string role = dt.Rows[0]["role"].ToString();
                    Session["username"] = dt.Rows[0]["userName"].ToString();
                    Session["userId"] = dt.Rows[0]["id"].ToString();
                    if (role == "admin")
                    {
                        Response.Redirect("admin.aspx");
                    }
                    else if (role == "student")
                    {
                        Response.Redirect("student_side.aspx");
                    }
                    else if (role == "teacher")
                    {
                        Response.Redirect("Teacher-DashBoard.aspx");
                    }
                    else
                    {
                        lblError.Visible = true;
                        lblError.Text = "Role not recognized!";
                    }
                }
                else
                {
                    lblError.Visible = true;
                    lblError.Text = "Invalid username or password!";
                }
            }
        }
    }
}