<%@ Page Title="Assingment" Language="C#" MasterPageFile="~/studentSide.Master" AutoEventWireup="true" CodeBehind="student_assignment.aspx.cs" Inherits="Learning_Management_System1.student_assignment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
 <style>
        .assignment-header {
            margin-bottom: 20px;
            padding: 15px;
            background: #f5f5f5;
            border-radius: 8px;
        }
        .question-container {
            margin-bottom: 25px;
            padding: 15px;
            border: 1px solid #ddd;
            border-radius: 8px;
            background: #fff;
        }
        .question-text {
            font-weight: bold;
            margin-bottom: 10px;
        }
        .guidelines {
            font-style: italic;
            color: #666;
            margin-bottom: 10px;
        }
        .points {
            font-size: 0.9em;
            color: #333;
            margin-bottom: 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <!-- Assignment Header -->
    <div class="assignment-header">
        <h2>
            <asp:Label ID="lblAssignmentTitle" runat="server" Text="Assignment Title"></asp:Label>
        </h2>
    </div>

    <!-- Questions -->
    <asp:Repeater ID="rptQuestions" runat="server" OnItemDataBound="rptQuestions_ItemDataBound">
        <ItemTemplate>
            <div class="question-container">
                <asp:HiddenField ID="hdnQuestionId" runat="server" Value='<%# Eval("QuestionId") %>' />

                <div class="question-text">
                    Q<%# Container.ItemIndex + 1 %>. <%# Eval("QuestionText") %>
                </div>
                
                <div class="guidelines"><%# Eval("Guidelines") %></div>
                <div class="points">Points: <%# Eval("Points") %></div>
                <div class="question-type">Type: <%# GetQuestionTypeDisplay(Eval("QuestionType").ToString()) %></div>

                <!-- Multiple Choice -->
                <asp:RadioButtonList ID="rblOptions" runat="server" Visible='<%# Eval("QuestionType").ToString().ToLower() == "mcq" %>' />

                <!-- True/False -->
                <asp:RadioButtonList ID="rblTrueFalse" runat="server" Visible='<%# Eval("QuestionType").ToString().ToLower() == "truefalse" %>'>
                    <asp:ListItem Text="True" Value="True"></asp:ListItem>
                    <asp:ListItem Text="False" Value="False"></asp:ListItem>
                </asp:RadioButtonList>

                <!-- Fill in the Blank -->
                <asp:TextBox ID="txtFillAnswer" runat="server" Visible='<%# Eval("QuestionType").ToString().ToLower() == "fillin" %>' CssClass="form-control" />

                <!-- Essay -->
                <asp:TextBox ID="txtEssayAnswer" runat="server" Visible='<%# Eval("QuestionType").ToString().ToLower() == "essay" %>' TextMode="MultiLine" Rows="5" CssClass="form-control" />
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <!-- Submit Button -->
    <asp:Button ID="btnSubmitAnswers" runat="server" Text="Submit Answers" CssClass="btn btn-primary" OnClick="btnSubmitAnswers_Click" />
</asp:Content>
