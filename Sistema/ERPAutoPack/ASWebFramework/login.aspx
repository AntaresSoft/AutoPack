<%@ Page Title="" Language="C#" MasterPageFile="~/masterDefault.Master" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="ASWebFramework.login" %>
<asp:Content ID="Main" ContentPlaceHolderID="cphMain" runat="server">
    <asp:UpdatePanel ID="upLogin" runat="server">
        <ContentTemplate>
            <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnLogin" CssClass="as-login-box">
                <asp:UpdateProgress ID="uppLogin" runat="server" AssociatedUpdatePanelID="upLogin">
                    <ProgressTemplate>
                        <div class="as-waiting-box">
                            <asp:Image ID="imgWaiting" runat="server" ImageUrl="~/resources/images/aswf_images/waiting.gif" /><br />
                            Signing in...
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <div class="as-login-username">
                    Username:
                    <asp:TextBox ID="txbUsername" runat="server"></asp:TextBox>
                </div>
                <div class="as-login-password">
                    Password:
                    <asp:TextBox ID="txbPassword" runat="server" TextMode="Password"></asp:TextBox>
                </div>
                <div class="as-buttons-area">
                    <asp:Button ID="btnLogin" runat="server" Text="Log in" OnClick="btnLogin_Click" CssClass="as-btn-login" />
                </div>
                <div class="as-error-message">
                    <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>