<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Info.aspx.cs" Inherits="BTL.Info" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <h1>Trang thông tin tài khoản</h1>
            <br />
            <h2 id="content" runat="server">...</h2>
             <asp:Button ID="btnHome" runat="server" Text="Về Trang Chủ" OnClick="btnHome_Click" />
        </div>
    </form>
</body>
</html>
