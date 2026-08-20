<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Form1.aspx.cs" Inherits="L3_LD_L18.Form1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>L3 Taxi Example</title>
    <link rel="stylesheet" type="text/css" href="style.css" />
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">

        <div>
            <asp:Label ID="LabelDriversFile" runat="server" Text="Drivers file:" CssClass="label" />
            <asp:FileUpload ID="FileUploadDrivers" runat="server" />
            <br />
            <asp:Label ID="LabelDriversError" runat="server" CssClass="validator" />
            <br /><br />

            <asp:Label ID="LabelCarsFile" runat="server" Text="Cars file:" CssClass="label" />
            <asp:FileUpload ID="FileUploadCars" runat="server" />
            <br />
            <asp:Label ID="LabelCarsError" runat="server" CssClass="validator" />
            <br />
            <br />
            <asp:Label ID="Label1" runat="server" Text="Min Age: "></asp:Label>
            <asp:TextBox ID="TextBoxM1" runat="server"></asp:TextBox>

            <asp:RequiredFieldValidator
                ID="ReqM1"
                runat="server"
                ControlToValidate="TextBoxM1"
                ErrorMessage="Min age required"
                CssClass="validator"
                Display="Dynamic" />

            <asp:RangeValidator
                ID="RangeM1"
                runat="server"
                ControlToValidate="TextBoxM1"
                MinimumValue="0"
                MaximumValue="100"
                Type="Integer"
                ErrorMessage="Min age must be 0–100"
                CssClass="validator"
                Display="Dynamic" />

            <br />
            <br />
            <asp:Label ID="Label2" runat="server" Text="Max Age: "></asp:Label>
            <asp:TextBox ID="TextBoxM2" runat="server"></asp:TextBox>

            <asp:RequiredFieldValidator
                ID="ReqM2"
                runat="server"
                ControlToValidate="TextBoxM2"
                ErrorMessage="Max age required"
                CssClass="validator"
                Display="Dynamic" />

            <asp:RangeValidator
                ID="RangeM2"
                runat="server"
                ControlToValidate="TextBoxM2"
                MinimumValue="0"
                MaximumValue="100"
                Type="Integer"
                ErrorMessage="Max age must be 0–100"
                CssClass="validator"
                Display="Dynamic" />

            <br>
            <asp:Label ID="LabelError" runat="server" CssClass="validator"></asp:Label>
            <br /><br />

            <asp:Label ID="LabelTitle" runat="server" Text="Taxi Results" CssClass="label"></asp:Label>

            <br />

            <asp:Button ID="Button1" runat="server" Text="Show Results"
                OnClick="Button1_Click" CssClass="button" />

            <br /><br />

            <asp:Table ID="TableDrivers" runat="server" CssClass="table"></asp:Table>
            <br />
            <asp:Table ID="TableCars" runat="server" CssClass="table"></asp:Table>
            <br />
            <asp:Table ID="TableTaxis" runat="server" CssClass="table"></asp:Table>
            <br />
            <asp:Table ID="TableUnique" runat="server" CssClass="table"></asp:Table>
            <br />
            <asp:Table ID="TableMostUsed" runat="server" CssClass="table"></asp:Table>

        </div>
    </form>
</body>
</html>