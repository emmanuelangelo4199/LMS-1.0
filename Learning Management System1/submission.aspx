<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="submission.aspx.cs" Inherits="Learning_Management_System1.submission" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .stats-box {
            background: #f4f6f9;
            padding: 15px;
            margin-bottom: 20px;
            border-radius: 8px;
            font-weight: bold;
            box-shadow: 0 1px 4px rgba(0,0,0,0.1);
        }
        .submission-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 30px;
        }
        .submission-table th, .submission-table td {
            border: 1px solid #ddd;
            padding: 10px 14px;
            text-align: left;
        }
        .submission-table th {
            background: #2193b0;
            color: #fff;
        }
        .submission-table tr:nth-child(even) {
            background: #f9f9f9;
        }
        .btn-danger {
            background-color: #f44336;
            color: white;
            border: none;
            padding: 6px 12px;
            border-radius: 4px;
            cursor: pointer;
        }
        .btn-danger:hover {
            background-color: #d32f2f;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Admin - Quiz Submissions & Scores</h2>
    <div class="stats-box">
        Total Students Submitted: <asp:Label ID="lblTotalSubmissions" runat="server" Text="0"></asp:Label>
    </div>
    <asp:GridView ID="gvQuizSubmissions" runat="server" CssClass="submission-table" AutoGenerateColumns="False">
    <Columns>
        <asp:BoundField DataField="StudentName" HeaderText="Student Name" />
        <asp:BoundField DataField="ExamID" HeaderText="Exam ID" />
        <asp:BoundField DataField="Score" HeaderText="Score" />
        <asp:BoundField DataField="SubmittedAt" HeaderText="Submitted On" />
    </Columns>
</asp:GridView>
</asp:Content>