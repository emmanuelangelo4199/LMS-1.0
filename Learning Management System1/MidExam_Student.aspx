<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MidExam_Student.aspx.cs" Inherits="Learning_Management_System1.MidExam_Student" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Exam</title>
    <style>
        body {
            background: #f4f6f9;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
        }
        .exam-container {
            width: 95%;
            max-width: 1100px;
            margin: 30px auto;
            padding: 25px;
            background: #fff;
            border-radius: 12px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.15);
        }
        h2, h3 {
            text-align: center;
            color: #003366;
        }
        .section {
            margin: 20px 0;
            padding: 20px;
            border: 1px solid #ddd;
            border-radius: 8px;
            background: #fafafa;
        }
        .question-block {
            margin-bottom: 20px;
            padding: 15px;
            border: 1px solid #eee;
            border-radius: 8px;
            background: #f9f9f9;
        }
        .question-text {
            font-weight: bold;
            margin-bottom: 10px;
            display: block;
        }
        .btn {
            display: inline-block;
            padding: 10px 16px;
            border: none;
            border-radius: 6px;
            color: #fff;
            background: #2196f3;
            cursor: pointer;
            font-size: 14px;
        }
        .btn:hover { background: #1976d2; }
        .aspNet-GridView {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }
        .aspNet-GridView th {
            background: #003366;
            color: #fff;
            padding: 10px;
            text-align: left;
        }
        .aspNet-GridView td {
            border: 1px solid #ddd;
            padding: 8px;
        }
        .aspNet-GridView tr:nth-child(even) { background: #f2f2f2; }
        .aspNet-GridView tr:hover { background: #eaf4ff; }
        .result-box {
            margin-top: 20px;
            padding: 15px;
            border: 2px solid #2e7d32;
            background: #f1f8f4;
            border-radius: 8px;
            text-align: center;
        }
        .result-summary {
            font-weight: bold;
            color: #2e7d32;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="exam-container">

            <!-- Section 1: Available Exams -->
            <div class="section">
                <h3>Available Exams</h3>
                <asp:GridView ID="gvExams" runat="server" AutoGenerateColumns="False" 
                    CssClass="aspNet-GridView"
                    OnSelectedIndexChanged="gvExams_SelectedIndexChanged" DataKeyNames="ExamID">
                    <Columns>
                        <asp:BoundField DataField="ExamID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="Title" HeaderText="Title" />
                        <asp:BoundField DataField="CourseCode" HeaderText="Course Code" />
                        <asp:BoundField DataField="TotalMarks" HeaderText="Total Marks" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Take Quiz" />
                    </Columns>
                </asp:GridView>
            </div>
<asp:ScriptManager ID="ScriptManager1" runat="server" />
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
            <asp:Panel ID="examSection" runat="server" CssClass="section" Visible="false">
                <h3>Exam Details</h3>
                <p><strong>Title:</strong> <asp:Label ID="lblExamTitle" runat="server" /></p>
                <p><strong>Course Code:</strong> <asp:Label ID="lblCourseCode" runat="server" /></p>

                <h4>Questions</h4>
                <asp:PlaceHolder ID="phQuestions" runat="server"></asp:PlaceHolder>

                <br />
                <asp:Button ID="btnSubmitExam" runat="server" Text="Submit Exam" CssClass="btn" OnClick="btnSubmitExam_Click" />
            </asp:Panel>

            <asp:Panel ID="resultsSection" runat="server" CssClass="section" Visible="false">
                <h3>Your Results</h3>

                <asp:Panel ID="resultBox" runat="server" CssClass="result-box" Visible="true">
                    <asp:Label ID="lblResultSummary" runat="server" CssClass="result-summary" Text="" />
                </asp:Panel>

                <br /><br />
                <asp:GridView ID="gvResults" runat="server" AutoGenerateColumns="False" CssClass="aspNet-GridView">
                    <Columns>
                        <asp:BoundField DataField="QuestionText" HeaderText="Question" />
                        <asp:BoundField DataField="AnswerText" HeaderText="Your Answer" />
                        <asp:BoundField DataField="Score" HeaderText="Score" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>
            </ContentTemplate>
</asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
