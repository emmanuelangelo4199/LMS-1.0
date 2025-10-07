<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="resource.aspx.cs" Inherits="Learning_Management_System1.resource" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title> Resources</title>
<style type="text/css">
*{
    margin: 0;
    padding: 0;
    box-sizing: border-box;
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
}

.card {
    flex: 1 1 220px;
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
    cursor: pointer;
}

a.card {
    text-decoration: none;
    color: inherit; 
    display: block; 
}

h3{color:white;}
    
.blue { background: #2196f3; }
.red { background: #f44336; }
.green { background: #001F3F; }
.yellow { background: #B22222; }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="container-content">
            <div class="main-content">

                <a href="Course.aspx" class="card blue">
                    <h3>Courses</h3>
                </a>

                <a href="MidExam.aspx" class="card red">
                    <h3>Quiz</h3>
                </a>

                <a href="#" class="card green">
                    <h3>Resources</h3>
                </a>

                <a href="submission.aspx" class="card yellow">
                    <h3 style="color:white">Submission(s)</h3>
                </a>

            </div>
        </div>
    </div>
</asp:Content>