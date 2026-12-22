<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ASLoading.ascx.cs" Inherits="ASWebFramework.UserControls.ASUserControls.ASLoading" %>
<div class="as-control-loading">
    <asp:UpdateProgress ID="uppLoading" runat="server">
        <ProgressTemplate>
            <div class="as-screen-disable" runat="server" id="divDisable" visible="false"></div>
            <div class="message-loading">
                <div><asp:Image ID="imgWaiting" runat="server" ImageUrl="~/resources/images/as_usercontrols_images/as-loading/waiting.gif" /></div>
                <div><asp:Label ID="lblMessage" runat="server"></asp:Label></div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</div>