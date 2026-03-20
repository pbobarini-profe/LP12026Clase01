<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="LP12026Clase01.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Apellido
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <br />
            Nombre <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            <br />
            <asp:RadioButton ID="RadioButton1" runat="server" GroupName="eCivil" Text="Soltero/a" />
            <asp:RadioButton ID="RadioButton2" runat="server" GroupName="eCivil" Text="Casado/a" />
            <asp:RadioButton ID="RadioButton3" runat="server" GroupName="eCivil" Text="Viudo/a" />
            <br />
            Fecha Nacimiento
            <asp:TextBox ID="TextBox3" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <asp:CheckBox ID="CheckBox1" runat="server" Text="Secundaria" />
            <asp:CheckBox ID="CheckBox2" runat="server" Text="Terciaria" />
            <asp:CheckBox ID="CheckBox3" runat="server" Text="Universitaria" />
            <br />
            Pais a viajar
            <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
            </asp:DropDownList>
&nbsp;<br />
            Ciudades que le gustaria viajar de ese pais<br />
            <asp:ListBox ID="ListBox1" runat="server" SelectionMode="Multiple" Width="234px"></asp:ListBox>
            <br />
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Mostrar" />
            <br />
            <asp:Label ID="Label1" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>
