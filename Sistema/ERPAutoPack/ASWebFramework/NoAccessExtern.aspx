<%@ Page Title="" Language="C#" MasterPageFile="~/masterDefault.Master" AutoEventWireup="true" CodeBehind="NoAccessExtern.aspx.cs" Inherits="ASWebFramework.NoAccessExtern" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphMain" runat="server">
    <div class="error-page">
        <div>
            You don't have the sufficient permissions to access this page
        </div>
        <div>
            <img src="resources/images/aswf_images/no-access.png" alt="No access" />
        </div>
    </div>
    <div class="as-align-center">
        Return to <a href='Default.aspx'>main page</a>
    </div>
</asp:Content>