<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="admin.aspx.cs" Inherits="Learning_Management_System1.admin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>DashBoard</title>
    <style type="text/css">
*{
    margin: 0;
    padding: 0;
    box-sizing: border-box;
}

.welcome-header {
    margin-bottom: 25px;
    padding: 20px;
    background: linear-gradient(90deg, #2196f3, #f44336);
    border-radius: 12px;
    color: white;
    box-shadow: 0 3px 8px rgba(0,0,0,0.2);
}

.welcome-header h2 {
    margin: 0;
    font-size: 26px;
}

.container {
    position: relative;
    width: 1080px;
    height: 400px;
    padding: 20px;
}

.container-content{
    display: flex;
    flex-direction: column;
    gap: 20px;
}

.main-content {
    display: flex;
    flex-wrap: wrap;
    gap: 20px; 
    justify-content: flex-start; 
    align-items: center;
}

.card {
    flex: 1 1 220px; /* grow, shrink, min width */
    max-width: 250px;
    height: 8rem;
    padding: 20px;
    color: white;
    border-radius: 8px;
    text-align: center;
    box-shadow: 0 2px 5px rgba(0,0,0,0.2);
    transition: transform 0.2s ease;
}

.card:hover {
    transform: translateY(-5px);
}
    
.blue { background: #2196f3; }
.red { background: #f44336; }
.green { background: #003366; }
.yellow { background: #8A0707; }

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">

         <div class="welcome-header">
            <h2>Welcome, <asp:Label ID="lblAdmin" runat="server" Text="Admin"></asp:Label> 🎓</h2>
            <p>Your overview at a glance</p>
        </div>

        <div class="container-content">
            <div class="main-content">

                <div class="card blue">
                    <h3> Courses</h3>
                    <p><asp:Label ID="lblCourses" runat="server" Text="0 Courses"></asp:Label></p>
                </div>
                <div class="card red">
                    <h3>Total Users</h3>
                    <p><asp:Label ID="lblUsers" runat="server" Text="0 Users"></asp:Label></p>
                </div>
                <div class="card green">
                    <h3>Enrolled Teachers</h3>
                    <p><asp:Label ID="lblTeachers" runat="server" Text="0 Teachers"></asp:Label></p>
                </div>
                <div class="card yellow">
                    <h3>Enrolled Students</h3>
                    <p><asp:Label ID="lblStudents" runat="server" Text="0 Students"></asp:Label></p>
                </div>
            </div>
        </div>
    </div>
                
</asp:Content>
