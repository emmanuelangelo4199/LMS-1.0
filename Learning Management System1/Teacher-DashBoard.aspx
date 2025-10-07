<%@ Page Title="" Language="C#" MasterPageFile="~/Teacher_Side.Master" AutoEventWireup="true" CodeBehind="Teacher-DashBoard.aspx.cs" Inherits="Learning_Management_System1.Teacher_DashBoard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
    font-family: 'Segoe UI', Arial, sans-serif;
    background: linear-gradient(120deg, #2193b0 0%, #6dd5ed 70%, #ff4e50 100%);
    margin: 0;
    min-height: 100vh;
}
.dashboard-container {
    width: 90%;
    max-width: 900px;
    margin: 40px auto;
    background: #fff;
    border-radius: 14px;
    box-shadow: 0 8px 24px rgba(33,147,176,0.13);
    padding: 32px 28px;
}
h2 {
    color: #2193b0;
    text-align: center;
    margin-bottom: 30px;
    font-weight: 700;
}

        .dashboard-grid {
    display: grid;
    grid-template-columns: repeat(2, 1fr);
    gap: 28px;
}
.dashboard-card {
    background: linear-gradient(120deg, #e3e3e3 80%, #ffffff 100%);
    border-radius: 10px;
    padding: 24px 18px;
    box-shadow: 0 2px 8px rgba(33,147,176,0.10);
    text-align: center;
    transition: box-shadow 0.2s;
}
.dashboard-card:hover {
    box-shadow: 0 4px 16px rgba(33,147,176,0.18);
}
.dashboard-card h3 {
    color: #ff4e50;
    margin-bottom: 12px;
}

        .dashboard-card a {
    display: inline-block;
    margin-top: 10px;
    color: #2193b0;
    text-decoration: none;
    font-weight: 600;
    transition: color 0.2s;
}
.dashboard-card a:hover {
    color: #ff4e50;
}
@media (max-width: 700px) {
    .dashboard-grid {
        grid-template-columns: 1fr;
    }
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <div class="dashboard-container">
            <h2>Teacher Dashboard</h2>
                <div class="dashboard-grid">
                <div class="dashboard-card">
                    <h3>Create Quiz/Exam</h3>
                    <p>Set new quizzes or exams for your students.</p>
                    <a href="Teacher-quiz-imp.aspx">Create Quiz</a>
                </div>
                <div class="dashboard-card">
                    <h3>Resources</h3>
                    <p>Upload or manage learning materials for your courses.</p>
                    <a href="resource.aspx">Manage Resources</a>
                </div>
                <div class="dashboard-card">
                    <h3>Student Scores</h3>
                    <p>View and manage student scores and grades.</p>
                    <a href="submission.aspx">View Scores</a>
                </div>
            </div>
        </div>
</asp:Content>
