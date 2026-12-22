<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="FileNotFound.aspx.cs" Inherits="ASWebFramework.FileNotFound" %>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="error-page">
        <div>
            Page not found:<br />
            <asp:Label ID="lblPage" runat="server"></asp:Label>
        </div>
        <div>
            <img src="resources/images/aswf_images/page-not-found.png" alt="Page not found" />
        </div>
    </div>
</asp:Content>
