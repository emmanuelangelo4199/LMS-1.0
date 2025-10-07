<%@ Page Title="" Language="C#" MasterPageFile="~/Teacher_Side.Master" AutoEventWireup="true" CodeFile="Teacher-quiz-imp.aspx.cs" Inherits="Learning_Management_System1.Teacher_quiz_imp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

        <style>
        .form-section { 
            margin-bottom: 20px; 
            padding: 15px; 
            background: #f9f9f9; 
            border-radius: 8px;
        }
        .label { 
            font-weight: bold; 
            display: block; 
            margin-bottom: 5px; 
        }
        .input { 
            width: 100%; 
            padding: 8px; 
            margin-bottom: 10px; 
        }
        .btn {
            padding: 8px 16px; 
            background: #2196f3; 
            color: #fff; 
            border: none; 
            border-radius: 5px; 
            cursor: pointer; }
        .btn:hover { 
            background: #1976d2; 
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="form-section">
        <h2>Create Quiz</h2>
        <label class="label">Quiz Title</label>
        <asp:TextBox ID="txtExamTitle" runat="server" CssClass="input"></asp:TextBox>

        <label class="label">Course Code</label>
        <asp:TextBox ID="txtCourseCode" runat="server" CssClass="input"></asp:TextBox>

        <label class="label">Duration (minutes)</label>
        <asp:TextBox ID="txtDuration" runat="server" CssClass="input"></asp:TextBox>

        <label class="label">Total Marks</label>
        <asp:TextBox ID="txtTotalMarks" runat="server" CssClass="input"></asp:TextBox>

        <asp:Button ID="btnSaveExam" runat="server" Text="Save Exam" CssClass="btn" OnClick="btnSaveExam_Click" />
    </div>

    <div class="form-section">
        <h2>Add Question</h2>
        <label class="label">Question Text</label>
        <asp:TextBox ID="txtQuestionText" runat="server" CssClass="input" TextMode="MultiLine" Rows="3"></asp:TextBox>

        <label class="label">Question Type</label>
        <asp:DropDownList ID="ddlQuestionType" runat="server" CssClass="input">
            <asp:ListItem Value="MCQ">Multiple Choice</asp:ListItem>
            <asp:ListItem Value="TrueFalse">True/False</asp:ListItem>
            <asp:ListItem Value="FillIn">Fill In</asp:ListItem>
            <asp:ListItem Value="Essay">Essay</asp:ListItem>
        </asp:DropDownList>

        <label class="label">Options (underscore comma separated, for MCQ/TrueFalse)</label>
        <asp:TextBox ID="txtOptions" runat="server" CssClass="input"></asp:TextBox>

        <label class="label">Correct Answer</label>
        <asp:TextBox ID="txtCorrectAnswer" runat="server" CssClass="input"></asp:TextBox>

        <label class="label">Guidelines (for Essay)</label>
        <asp:TextBox ID="txtGuidelines" runat="server" CssClass="input" TextMode="MultiLine" Rows="2"></asp:TextBox>

        <asp:Button ID="btnSaveQuestion" runat="server" Text="Add Question" CssClass="btn" OnClick="btnSaveQuestion_Click" />
    </div>
</asp:Content>
