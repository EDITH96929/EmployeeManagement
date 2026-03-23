989<%@ Master Language="C#" AutoEventWireup="true" CodeBehind="login.master.cs" Inherits="EmployeeManagement.VIEW.login" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title></title>
    <asp:ContentPlaceHolder ID="head" runat="server">
    </asp:ContentPlaceHolder>
    <style type="text/css">
        #Password1 {
            width: 222px;
            height: 37px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <p>
        <label>User ID</label>
            <asp:TextBox ID="TextBox1" runat="server" Height="34px" Width="228px"></asp:TextBox>
        </p>
        <p>
        <label>Password</label>
            <input id="Password1" type="password" /></p>
        <p>
            <asp:Button ID="Button1" runat="server" Text="Log In" Width="91px" />
        </p>
        <p>
            &nbsp;</p>
    </form>
</body>
</html>
