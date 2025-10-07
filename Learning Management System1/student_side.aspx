<%@ Page Title="" Language="C#" MasterPageFile="~/studentSide.Master" AutoEventWireup="true" CodeBehind="student_side.aspx.cs" Inherits="Learning_Management_System1.student_side" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Student Dashboard</title>
    <style type="text/css">
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Segoe UI', sans-serif;
        }

        body {
            background: #f4f7fb;
        }

        .dashboard-container {
            width: 95%;
            margin: 20px auto;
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

        .main-content {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
        }

        .card {
            background: white;
            border-radius: 12px;
            padding: 20px;
            text-align: center;
            box-shadow: 0 3px 6px rgba(0,0,0,0.1);
            transition: all 0.3s ease;
        }

        .card:hover {
            transform: translateY(-6px);
            box-shadow: 0 5px 12px rgba(0,0,0,0.2);
        }

        .card h3 {
            margin-bottom: 10px;
            font-size: 20px;
            color: #003366;
        }

        .card p {
            font-size: 16px;
            font-weight: bold;
        }

        .blue { border-top: 6px solid #2196f3; }
        .red { border-top: 6px solid #f44336; }
        .gradient { border-top: 6px solid #8A0707; }

        .progress-bar {
            margin-top: 12px;
            background: #ddd;
            border-radius: 20px;
            height: 10px;
            width: 100%;
            overflow: hidden;
        }

        .progress-fill {
            height: 10px;
            border-radius: 20px;
        }

        .progress-blue { background: #2196f3; width: 70%; }
        .progress-red { background: #f44336; width: 50%; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="dashboard-container">
        <!-- Welcome -->
        <div class="welcome-header">
            <h2>Welcome, <asp:Label ID="lblStudentName" runat="server" Text="John Doe"></asp:Label> 🎓</h2>
            <p>Your academic overview at a glance</p>
        </div>

        <!-- Main Cards -->
        <div class="main-content">
            <div class="card blue">
                <h3>Enrolled Courses</h3>
                <p><asp:Label ID="lblCourses" runat="server" Text="4 Courses"></asp:Label></p>
            </div>

            <div class="card red">
                <h3>Assignments</h3>
                <p><asp:Label ID="lblAssignments" runat="server" Text="2 Submitted / 1 Pending"></asp:Label></p>
                <div class="progress-bar"><div class="progress-fill progress-red"></div></div>
            </div>

            <div class="card gradient">
                <h3>Scores</h3>
                <p><asp:Label ID="lblScores" runat="server" Text="Average: 85% (B+)"></asp:Label></p>
                <div class="progress-bar"><div class="progress-fill progress-blue"></div></div>
            </div>

            <div class="card blue">
                <h3>Notifications</h3>
                <p><asp:Label ID="lblNotifications" runat="server" Text="3 New"></asp:Label></p>
            </div>
        </div>
    </div>
</asp:Content>
