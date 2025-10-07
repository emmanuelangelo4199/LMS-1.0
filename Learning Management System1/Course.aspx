<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Course.aspx.cs" Inherits="Learning_Management_System1.Course" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background: url('images/background.jpg') no-repeat center center fixed;
            background-size: cover;
            font-family: 'Segoe UI', Arial, sans-serif;
        }
        .course-form-container {
            width: 400px;
            margin: 60px auto;
            padding: 32px 28px;
            background: rgba(255,255,255,0.92);
            border-radius: 14px;
            box-shadow: 0 8px 24px rgba(33,147,176,0.13);
        }
        h2 {
            text-align: center;
            color: #2193b0;
            margin-bottom: 22px;
            font-weight: 700;
        }
        label {
            display: block;
            margin-bottom: 7px;
            color: #2193b0;
            font-weight: 500;
        }
        .input {
            width: 100%;
            padding: 8px;
            margin-bottom: 16px;
            border: 1.5px solid #2193b0;
            border-radius: 5px;
            background-color: #f8faff;
            font-size: 1rem;
            text-align: center;
            transition: border 0.2s, box-shadow 0.2s;
        }
        .input:focus {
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
            .course-form-container {
                width: 97%;
                padding: 15px 8px;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="course-form-container">
        <h2>Add New Course</h2>
        <label for="txtCourseName">Course Name:</label>
        <asp:TextBox ID="txtCourseName" runat="server" CssClass="input" />

        <label for="txtCourseCode">Course Code:</label>
        <asp:TextBox ID="txtCourseCode" runat="server" CssClass="input" />

        <label for="txtCourseDesc">Description:</label>
        <asp:TextBox ID="txtCourseDesc" runat="server" CssClass="input" TextMode="MultiLine" Rows="3" />

        <asp:Button ID="btnAddCourse" runat="server" Text="Add Course" CssClass="button" Onclick="btnAddCourse_Click" />
    </div>
</asp:Content>
