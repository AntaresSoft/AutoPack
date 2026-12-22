<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UserMenuControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.UserMenuControl" %>
<asp:UpdatePanel ID="upUserMenu" runat="server">
    <ContentTemplate>
        <div id="divLogin" runat="server" class="as-user-bar">
            <a onclick="showHideUserMenu()">
                <div id="divUserPhoto" runat="server" class="as-user-profile">
                    <asp:Image ID="ibtnUserPhoto" runat="server" ImageUrl="~/resources/images/aswf_images/yourPhotoHere.png" AlternateText="User Photo" />
                </div>
            </a>
            <div class="as-login">
                <div id="divUserNotifications" runat="server" visible="false" class="as-newitem-notification"><asp:Label ID="lblUserNotifications" runat="server"></asp:Label></div>
                <div class="as-user-name" onclick="showHideUserMenu()"><asp:Label ID="lblUsername" runat="server" Text=""></asp:Label></div>
                <div class="as-button">
                    <svg width="10" height="10" onclick="showHideUserMenu()">
                        <path id="btnUsrMnLn1" d="M0,3 5,8" stroke="#444" stroke-width="2" />
                        <path id="btnUsrMnLn2" d="M5,8 10,3" stroke="#444" stroke-width="2" />
                    </svg>
                </div>
            </div>
            <div id="UserMenu" class="as-user-menu">
                <ul>
                    <li><a href="/options/user_profile.aspx"><div class="as-user-menu-option">Mi Perfil</div></a></li>
                    <li class="as-logout-button"><a href="/logout.aspx"><div class="as-user-menu-option">Log out</div></a></li>
                </ul>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>