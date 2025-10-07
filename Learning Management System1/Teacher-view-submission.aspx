<%@ Page Title="" Language="C#" MasterPageFile="~/Teacher_Side.Master" AutoEventWireup="true" CodeBehind="Teacher-view-submission.aspx.cs" Inherits="Learning_Management_System1.Teacher_view_submission" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style>
        .submission-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }
        .submission-table th, .submission-table td {
            border: 1px solid #2193b0;
            padding: 8px 12px;
            text-align: left;
        }
        .submission-table th {
            background: #2193b0;
            color: #fff;
        }
        .submission-table tr:nth-child(even) {
            background: #f2f2f2;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <h2>Student Submissions</h2>
    <asp:GridView ID="gvSubmissions" runat="server" CssClass="submission-table" AutoGenerateColumns="False">
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="Submission ID" />
            <asp:BoundField DataField="StudentName" HeaderText="Student Name" />
            <asp:BoundField DataField="FileName" HeaderText="File Name" />
            <asp:BoundField DataField="SubmittedOn" HeaderText="Submitted On" />
        </Columns>
    </asp:GridView>
</asp:Content>string marksQuery = "SELECT ... FROM ...";string marksQuery = "SELECT ... FROM ...";
