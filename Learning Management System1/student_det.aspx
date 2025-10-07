        <%@ Page Language="C#" AutoEventWireup="true" CodeFile="student_det.aspx.cs" Inherits="Learning_Management_System1.student_det" %>

        <!DOCTYPE html>

        <html xmlns="http://www.w3.org/1999/xhtml">
        <head runat="server">
        <title>Student Entry</title>

        <style>
        body {
        font-family: 'Segoe UI', Arial, sans-serif;
        margin: 0;
        background: linear-gradient(120deg, #2193b0 0%, #6dd5ed 70%, #ff4e50 100%);
        min-height: 100vh;
        }

        form {
        width: 380px;
        margin: 40px auto;
        padding: 28px 22px;
        background: linear-gradient(120deg, #ffffff 80%, #e3e3e3 100%);
        border-radius: 14px;
        box-shadow: 0 8px 24px rgba(33,147,176,0.13);
        }

        h2 {
        text-align: center;
        color: #2193b0;
        margin-bottom: 22px;
        font-weight: 700;
        letter-spacing: 1px;
        }

        label {
        display: block;
        margin-bottom: 7px;
        color: #2193b0;
        font-weight: 500;
        }

        input[type="text"],
        input[type="email"] {
        width: 100%;
        padding: px;
        margin-bottom: 16px;
        border: 1.5px solid #2193b0;
        border-radius: 5px;
        background-color: #f8faff;
        font-size: 1rem;
        text-align: center;
        transition: border 0.2s, box-shadow 0.2s;
        }

        input:focus {
        border-color: #ff4e50;
        box-shadow: 0 0 6px #ff4e5055;
        outline: none;
        }

        .button {
        width: 100%;
        padding: 11px 0;
        background: linear-gradient(90deg, #2193b0 0%, #ff4e50 100%);
        color: white;
        border: none;
        border-radius: 5px;
        font-size: 1.05rem;
        font-weight: 700;
        cursor: pointer;
        box-shadow: 0 2px 8px rgba(33,147,176,0.10);
        transition: background 0.2s;
        }

        .button:hover {
        background: linear-gradient(90deg, #ff4e50 0%, #2193b0 100%);
        }

        @media (max-width: 500px) {
        form {
        width: 97%;
        padding: 15px 8px;
        }
        }
        </style>
        </head>
        <body>
        <form id="form1" runat="server">
        <h2>Student Entry</h2>
        <label for="studentName">Full Name:</label>
        <asp:TextBox type="text" id="studentName" name="studentName" runat="server" required />

        <label for="studentEmail">Email:</label>
        <asp:TextBox type="email" id="txtEmail" name="txtEmail" runat="server" required /> 

        <label for="studentId">Student ID:</label>
        <asp:TextBox type="text" id="txtStudentId" name="txtStudentId" runat="server" required /> 
        <label for="studentClass">Course:</label>
        <asp:TextBox type="text" id="txtCourse" name="txtCourse" runat="server" required />

        <asp:Button ID="btnAddStudent" Text="Submit" runat="server" CssClass="button" OnClick="btnAddStudent_Click"/>
        </form>
        </body>
        </html>
