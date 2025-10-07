<%@ Page Language="C#" AutoEventWireup="true" CodeFile="teacher_det.aspx.cs" Inherits="Learning_Management_System1.teacher_det" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        body {
    font-family: 'Segoe UI', Arial, sans-serif;
    margin: 0;
    background: linear-gradient(120deg, #1e3c72 0%, #2a5298 50%, #ff4e50 100%);
    min-height: 100vh;
}

form {
    width: 400px;
    margin: 40px auto;
    padding: 30px 25px;
    background: linear-gradient(120deg, #ffffff 70%, #e3e3e3 100%);
    border-radius: 15px;
    box-shadow: 0 8px 24px rgba(30,60,114,0.15);
}

h2 {    
    text-align: center;
    color: #ff4e50;
    margin-bottom: 25px;
    font-weight: 700;
    letter-spacing: 1px;
}

label {
    display: block;
    margin-bottom: 8px;
    color: #1e3c72;
    font-weight: 500;
}

input[type="text"],
input[type="email"],
input[type="tel"],
input[type="number"],
select {
    width: 100%;
    padding: 4px;
    margin-bottom: 18px;
    text-align: center; 
    border: 1.5px solid #2a5298;
    border-radius: 6px;
    background-color: #f8faff;
    font-size: 1rem;
    transition: border 0.2s, box-shadow 0.2s;
}

input:focus,
select:focus {
    border-color: #ff4e50;
    box-shadow: 0 0 6px #ff4e5055;
    outline: none;
}

select {
    background: linear-gradient(90deg, #f8faff 80%, #e3e3e3 100%);
    color: #1e3c72;
}

.button {
    width: 100%;
    padding: 12px 0;
    background: linear-gradient(90deg, #1e3c72 0%, #ff4e50 100%);
    color: white;
    border: none;
    border-radius: 6px;
    font-size: 1.1rem;
    font-weight: 700;
    cursor: pointer;
    box-shadow: 0 2px 8px rgba(30,60,114,0.12);
    transition: background 0.2s;
}

button:hover {
    background: linear-gradient(90deg, #ff4e50 50%, #1e3c72 50%);
    color: #fff;
}

.return-btn {
    width: 50%;
    padding: 12px 0;
    margin-top: 10px;
    background: linear-gradient(90deg, #ff4e50 0%, #1e3c72 100%);
    color: #fff;
    border: none;
    border-radius: 6px;
    font-size: 1rem;
    font-weight: 400;
    cursor: pointer;
    box-shadow: 0 2px 8px rgba(30,60,114,0.12);
    transition: background 0.2s;
}
.return-btn:hover {
    background: linear-gradient(90deg, #1e3c72 0%, #ff4e50 100%);
    color: #fff;
}

@media (max-width: 500px) {
    form {
        width: 95%;
        padding: 18px 15px;
    }
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
       <h2>Teacher Registration</h2>

        <label for="txtName">Full Name:</label>
        <asp:TextBox ID="txtName" runat="server" CssClass="input" /><br /><br />

        <label for="txtEmail">Email:</label>
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="input" /><br /><br />

        <label for="ddlSubject">Subject:</label>
        <asp:DropDownList ID="ddlSubject" runat="server" CssClass="input">
            <asp:ListItem Text="Select a subject" Value="" />
            <asp:ListItem Text="Mathematics" Value="Mathematics" />
            <asp:ListItem Text="Science" Value="Science" />
            <asp:ListItem Text="English" Value="English" />
            <asp:ListItem Text="History" Value="History" />
            <asp:ListItem Text="Computer Science" Value="Computer Science" />
        </asp:DropDownList><br /><br />

                <label for="txtPhone">Phone Number:</label>
        <asp:TextBox ID="txtPhone" runat="server" TextMode="Phone" CssClass="input" /><br /><br />

        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="button" OnClick="btnSubmit_Click" />

        <asp:Button ID="btnReturn" runat="server" Text="Return" CssClass="return-btn" OnClick="btnReturn_Click" />
    </form>
</body>
</html>
