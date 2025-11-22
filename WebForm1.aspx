<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="proyecto__calculadora.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>proyecto_calculadora</title>
    <link href="css/Style.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        
        <h1 id="calculadora" style="background-color: #FFFFFF">calculadora</h1>

        <div>
            <asp:Label ID="lresultado" runat="server" Text="" BackColor="Red" BorderColor="Black"></asp:Label>   
        </div>
        <div > 
            <asp:Button ID="b0" runat="server" Text="0" OnClick="b0_Click" BorderColor="#FF3399" Height="26px" Width="25px"  />
            <asp:Button ID="b1" runat="server" Text="1" OnClick="b1_Click" style="width: 21px" BorderColor="#FF3399" />
            <asp:Button ID="b2" runat="server" Text="2" OnClick="b2_Click" BorderColor="#FF3399" />
            <asp:Button ID="b3" runat="server" Text="3" OnClick="b3_Click" BorderColor="#FF3399" />
            <asp:Button ID="Braiz" runat="server" Text="√ " OnClick="Braiz_Click" BorderColor="#FF3399" />

        </div>
        <div > 
            <asp:Button ID="b4" runat="server" Text="4" OnClick="b4_Click" BorderColor="#FF3399" />
            <asp:Button ID="b5" runat="server" Text="5" OnClick="b5_Click" BorderColor="#FF3399"/>
            <asp:Button ID="b6" runat="server" Text="6" Onclick="b6_Click" Height="27px" Width="22px" BorderColor="#FF3399"/>
            <asp:Button ID="Bmulti" runat="server" Text="*" Height="25px" OnClick="Bmulti_Click" Width="22px" BorderColor="#FF3399" />
            <asp:Button ID="Bcuadrado" runat="server" Text="v2" OnClick="Bcuadrado_Click" BorderColor="#FF3399" />
        </div>
        <div >
            <asp:Button ID="b7" runat="server" Text="7" Onclick="b7_Click" Width="21px" BorderColor="#FF3399"/>
            <asp:Button ID="b8" runat="server" Text="8" Onclick="b8_Click" BorderColor="#FF3399"/>
            <asp:Button ID="b9" runat="server" Text="9" Onclick="b9_Click" BorderColor="#FF3399"/>
            <asp:Button ID="Bdivi" runat="server" Text="➗" OnClick="Bdivi_Click" BorderColor="#FF3399" />
            <asp:Button ID="Bcubica" runat="server" Text="v3" OnClick="Bcubica_Click" style="height: 26px" BorderColor="#FF3399" />
        </div>
        <div>
            <asp:Button ID="bsuma" runat="server" Text="+" OnClick="bsuma_Click" BorderColor="#FF3399" Height="26px" Width="24px" />
            <asp:Button ID="bresta" runat="server" Text="-" OnClick="bresta_Click" BorderColor="#FF3399" />
            <asp:Button ID="bigual" runat="server" Text="=" OnClick="bigual_Click" BorderColor="#FF3399" />
            <asp:Button ID="bfactorial" runat="server" Text="n!" OnClick="bfactorial_Click" BorderColor="#FF3399" />
            <asp:Button ID="Bfibo" runat="server" Text="F" OnClick="bfibo_Click" BorderColor="#FF3399" />
            <asp:Button ID="bclear" runat="server" Text="C" OnClick="bclear_Click" BorderColor="#FF3399" />
        </div>

    </form>
</body>
</html>
