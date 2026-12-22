<%@ Page Title="" Language="C#" MasterPageFile="~/masterPagesFull.master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="ASWebFramework._default" %>
<%@ Register Src="~/UserControls/FrameworkControls/AppMenuControl.ascx" TagPrefix="AntaresSoft" TagName="AppMenuControl" %>
<%@ Register Src="~/UserControls/FrameworkControls/SystemMessageControl.ascx" TagPrefix="AntaresSoft" TagName="SystemMessageControl" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Actions" ContentPlaceHolderID="cphActions" runat="server">
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="homepage">
        <AntaresSoft:SystemMessageControl runat="server" ID="SystemMessageControl" ShowSystemMessage="true"/>
        <AntaresSoft:SystemMessageControl runat="server" ID="SystemMessageControlAvisos" ShowSystemMessage="false" CssClass="mensaje-avisos"/>
        <AntaresSoft:AppMenuControl runat="server" ID="AppMenuControl" />
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
