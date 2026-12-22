<%@ Page Title="" Language="C#" MasterPageFile="~/masterDefault.master" AutoEventWireup="true" CodeBehind="user_setup.aspx.cs" Inherits="ASWebFramework.user_setup" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="cphMain" runat="server">
    <div class="user-setup">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox runat="server" ID="ASMessageBox" OnButtonClick="ASMessageBox_ButtonClick" />
                <div class="as-popup-windows">
                    <div class="as-data-area">
                        <div class="as-title">Password Reset</div>
                        <asp:Panel ID="pnlUserPasswordReset" runat="server" DefaultButton="btnResetPassword">
                            <asp:HiddenField ID="hfldUsuarioID" runat="server" Value="-1" />
                            <div class="as-data-instructions">
                                Ingresa tu nuevo password para continuar:
                            </div>
                            <div class="as-data-spacer"></div>
                            <div class="as-field user">
                                <div class="as-label">Username:</div>
                                <div class="as-value"><asp:Label ID="lblUsername" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field password">
                                <div class="as-label">Nuevo password:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbPassword" runat="server" TextMode="Password" MaxLength="100"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txbPassword" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Ingresa el nuevo password" ValidationGroup="Password" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field password">
                                <div class="as-label">Confirmar password:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbPassword2" runat="server" TextMode="Password" MaxLength="100"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPassword2" runat="server" ControlToValidate="txbPassword2" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Vuelve a ingresar el nuevo password" ValidationGroup="Password" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="cmvPassword" runat="server" ControlToValidate="txbPassword2" ControlToCompare="txbPassword" 
                                        ValidationGroup="Password" Display="Dynamic"
                                        ErrorMessage="Los passwords no coinciden" CssClass="as-error-message" ></asp:CompareValidator>
                                </div>
                            </div>
                            <div class="as-buttons-area as-align-center">
                                <asp:Button ID="btnResetPassword" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Password" OnClick="btnResetPassword_Click" />
                                <div class="as-error-message">
                                    <asp:Label ID="lblErrorMessagePassword" runat="server"></asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
