<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="ASWebFramework.template._default" %>
<%@ Register Src="~/UserControls/FrameworkControls/AppMenuControl.ascx" TagPrefix="AntaresSoft" TagName="AppMenuControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Section Name
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:ImageButton ID="ibtnHome" runat="server" ImageUrl="~/resources/images/menu_images/home.png" AlternateText="Home" OnClick="ibtnHome_Click" />
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <AntaresSoft:AppMenuControl runat="server" ID="AppMenuControl" MenuSection="MenuSectionName" />
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
