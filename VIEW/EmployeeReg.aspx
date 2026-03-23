<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EmployeeReg.aspx.cs" Inherits="EmployeeManagement.VIEW.EmployeeReg" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Employee Registration</title>

    <style>
        body {
            font-family: Arial;
            background-color: #f4f4f4;
        }

        .container {
            width: 500px;
            margin: auto;
            margin-top: 40px;
            background: white;
            padding: 20px;
            border: 1px solid #ccc;
        }

        h2 {
            text-align: center;
        }

        table {
            width: 100%;
        }

        td {
            padding: 6px;
        }

        .btn {
            padding: 6px 12px;
            margin: 3px;
        }

        .grid {
            margin-top: 15px;
        }
    </style>

</head>
<body>

<form id="form1" runat="server">

<div class="container">

<h2>Employee Management</h2>

<table>

<tr>
<td>ID</td>
<td>
<asp:TextBox ID="txtId" runat="server"></asp:TextBox>
</td>
</tr>

<tr>
<td>Name</td>
<td>
<asp:TextBox ID="txtName" runat="server"></asp:TextBox>
</td>
</tr>

<tr>
<td>Age</td>
<td>
<asp:TextBox ID="txtAge" runat="server"></asp:TextBox>
</td>
</tr>

<tr>
<td colspan="2" align="center">

<asp:Button ID="btnInsert" runat="server" Text="Insert"
CssClass="btn" OnClick="btnInsert_Click" />

<asp:Button ID="btnUpdate" runat="server" Text="Update"
CssClass="btn" OnClick="btnUpdate_Click" />

<asp:Button ID="btnDelete" runat="server" Text="Delete"
CssClass="btn" OnClick="btnDelete_Click" />

<asp:Button ID="btnGetAll" runat="server" Text="Get All"
CssClass="btn" OnClick="btnGetAll_Click" />

<asp:Button ID="btnGetById" runat="server" Text="Get By Id"
CssClass="btn" OnClick="btnGetById_Click" />

</td>
</tr>

</table>

<div class="grid">

<asp:GridView ID="GridView1" runat="server"
BorderWidth="1"
AutoGenerateColumns="true">
</asp:GridView>

</div>

</div>

</form>

</body>
</html>