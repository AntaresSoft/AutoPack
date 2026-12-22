<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="ASWebFramework.options._default" %>
<%@ Register Src="~/UserControls/FrameworkControls/AppMenuControl.ascx" TagPrefix="AntaresSoft" TagName="AppMenuControl" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Opciones
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Actions" ContentPlaceHolderID="cphActions" runat="server">
    <asp:ImageButton ID="ibtnHome" runat="server" ImageUrl="~/resources/images/menu_images/home.png" AlternateText="Home" OnClick="ibtnHome_Click" />
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="options-page">
        <AntaresSoft:AppMenuControl runat="server" ID="AppMenuControl" MenuSection="Options" />
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
