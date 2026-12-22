<%@ Page Title="" Language="C#" MasterPageFile="~/masterDefault.Master" AutoEventWireup="true" CodeBehind="GenericErrorPage.aspx.cs" Inherits="ASWebFramework.GenericErrorPage" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphMain" runat="server">
    <div class="error-page">
        <div>
            We are sorry, an error occurred on the page.<br />
            If error persists please contact the webpage administrator.
        </div>
        <div>
            <img src="resources/images/aswf_images/error.png" alt="Error" />
        </div>
        <div id="divShowMessage" runat="server" class="as-error-message">
            Message: <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
        </div>
    </div>
    <div class="as-align-center">
        Rerturn to <a href='Default.aspx'>main page</a>
    </div>
</asp:Content>
