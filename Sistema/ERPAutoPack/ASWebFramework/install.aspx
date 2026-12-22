<%@ Page Title="" Language="C#" MasterPageFile="~/masterDefault.Master" AutoEventWireup="true" CodeBehind="install.aspx.cs" Inherits="ASWebFramework.install" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Header" ContentPlaceHolderID="cphHeader" runat="server">
</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="cphMain" runat="server">
    <div class="system-install">
        <asp:UpdatePanel ID="upCreateUser" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <div class="as-data install-menu">
                    <div class="as-title">AS WEB FRAMEWORK INSTALLATION</div>
                    <div id="divMenu" runat="server">
                        <div class="as-buttons-area">
                            <div class="as-field">
                                <div class="as-label"><asp:Button ID="btnInitialConfiguration" runat="server" Text="Initial Configuration" OnClick="btnInitialConfiguration_Click" /></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label"><asp:Button ID="btnChangeDBPassword" runat="server" Text="Change Database Password" OnClick="btnChangeDBPassword_Click" /></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label"><asp:Button ID="btnCreateDatabase" runat="server" Text="Create Framework Database" OnClick="btnCreateDatabase_Click" /></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label"><asp:Button ID="btnTestConnection" runat="server" Text="Test Database Connection" OnClick="btnTestConnection_Click" /></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label"><asp:Button ID="btnAdminUser" runat="server" Text="Create Administrator User" OnClick="btnAdminUser_Click" /></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label"><asp:Button ID="btnStart" runat="server" Text="START" OnClick="btnStart_Click" /></div>
                            </div>
                        </div>
                    </div>
                    <asp:Panel ID="pnlInitialConfiguration" runat="server" DefaultButton="btnOkConfiguration">
                        <div class="as-title">Initial Configuration</div>
                        <div class="as-field">
                            <div class="as-label">APP_NAME:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbAppName" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Connection String Name:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbConnStrName" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Connection String:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbConnectionString" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnOkConfiguration" runat="server" Text="OK" ValidationGroup="Configuration" OnClick="btnOkConfiguration_Click" />
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlChangeDBPassword" runat="server">
                        <div class="as-title">
                            Change Database Password:
                        </div>
                        <div>
                            Old DB Password:<br />
                            <asp:TextBox ID="txbChangeDBPasswordOld" runat="server" TextMode="Password" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvChangeDBPasswordOld" runat="server" ControlToValidate="txbChangeDBPasswordOld"
                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="ChangeDBPassword" CssClass="as-error-message"
                                ErrorMessage="<br />Enter old DB password" ></asp:RequiredFieldValidator>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnSaveChangeDBPassword" runat="server" Text="Change Password" CssClass="as-btn-save" ValidationGroup="ChangeDBPassword" OnClick="btnSaveChangeDBPassword_Click" />
                            <asp:Button ID="btnCancelChangeDBPassword" runat="server" Text="Cancel" CssClass="btn-cancelar" OnClick="btnCancelChangeDBPassword_Click" />
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="divCreateUser" runat="server" DefaultButton="btnCreateUser" >
                        <div class="as-title">
                            Create Administrator User:
                        </div>
                        <div>
                            Username:<br />
                            <asp:TextBox ID="txbUsername" runat="server" Text="Administrator" Enabled="false"></asp:TextBox>
                        </div>
                        <div>
                            Password:<br />
                            <asp:TextBox ID="txbPassword" runat="server" TextMode="Password" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txbPassword"
                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="CreateUser" CssClass="as-error-message"
                                ErrorMessage="<br />Enter your password" ></asp:RequiredFieldValidator>
                        </div>
                        <div>
                            Confirm password:<br />
                            <asp:TextBox ID="txbPassword2" runat="server" TextMode="Password" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPassword2" runat="server" ControlToValidate="txbPassword2"
                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="CreateUser" CssClass="as-error-message"
                                ErrorMessage="<br />Retype password to confirm" ></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cvPassword2" runat="server" ControlToValidate="txbPassword2" ControlToCompare="txbPassword"
                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="CreateUser" CssClass="as-error-message"
                                ErrorMessage="<br />Confirmation password does not match"></asp:CompareValidator>
                        </div>
                        <div>
                            Email:<br />
                            <asp:TextBox ID="txbEmail" runat="server" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxbEmail" runat="server" ControlToValidate="txbEmail"
                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="CreateUser" CssClass="as-error-message"
                                ErrorMessage="<br />The email is required" ></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txbEmail"  ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                Display="Dynamic" SetFocusOnError="True" ValidationGroup="CreateUser" CssClass="as-error-message"
                                ErrorMessage="<br />Invalid email address"></asp:RegularExpressionValidator>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnCreateUser" runat="server" Text="Create admin user" ValidationGroup="CreateUser" OnClick="btnCreateUser_Click" />
                            <asp:Button ID="btnCancelCreateUser" runat="server" Text="Cancel" CssClass="btn-cancelar" OnClick="btnCancelCreateUser_Click" />
                        </div>
                    </asp:Panel>
                    <div id="divDeleteInstall" runat="server">
                        <div class="as-title">
                            Administrator user has been created.<br />
                            To continue, delete or rename install.aspx file
                        </div>
                        <div class="as-buttons-area">
                            <a href="default.aspx">START</a>
                        </div>
                    </div>
                    <div class="as-error-message">
                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
