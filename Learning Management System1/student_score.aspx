<%@ Page Title="" Language="C#" MasterPageFile="~/studentSide.Master" AutoEventWireup="true" CodeBehind="student_score.aspx.cs" Inherits="Learning_Management_System1.student_score" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }
        th, td {
            border: 1px solid #ccc;
            padding: 10px;
            text-align: center;
        }
        th {
            background: #003366;
            color: white;
        }
        tr:nth-child(even) {
            background: #f2f2f2;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>📊 My Scores</h2>

    <asp:GridView ID="gvScores" runat="server" AutoGenerateColumns="false" CssClass="table">
        <Columns>
            <asp:BoundField DataField="AssignmentTitle" HeaderText="Assignment" />
            <asp:BoundField DataField="Score" HeaderText="Score" />
            <asp:BoundField DataField="Total" HeaderText="Total" />
            <asp:BoundField DataField="Percentage" HeaderText="Percentage" />
            <asp:BoundField DataField="DateTaken" HeaderText="Date Taken" DataFormatString="{0:dd/MM/yyyy}" />
        </Columns>
    </asp:GridView>
</asp:Content>
