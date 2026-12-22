<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SystemMessageControl.ascx.cs" Inherits="ASWebFramework.UserControls.FrameworkControls.SystemMessageControl" %>
<div id="divSysMessage" runat="server" class="as-app-message as-sys-message" visible="false">
    <div class="as-app-message-header-bar"><asp:Label ID="lblSysMessageTitle" runat="server"></asp:Label></div>
    <div class="as-app-message-body">
        <asp:Label ID="lblSysMessage" runat="server"></asp:Label>
    </div>
</div>
<div id="divCustomMessage" runat="server" class="as-app-message" visible="false">
    <div class="as-app-message-header-bar"><asp:Label ID="lblCustomMessageTitle" runat="server"></asp:Label></div>
    <div class="as-app-message-body">
        <asp:Label ID="lblCustomMessage" runat="server">TEST</asp:Label>
    </div>
</div>