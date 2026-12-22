<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="users.aspx.cs" Inherits="ASWebFramework.security.users" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/users.png" />
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Usuarios
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="security-pages users-panel">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlUserData" runat="server" DefaultButton="btnSaveUser" Visible="false" CssClass="as-data-area">
                    <div class="as-title"><asp:Label ID="lblUserAddEditTitle" runat="server" Text="Add"></asp:Label> User</div>
                    <div class="as-field as-required">
                        <div class="as-field">
                            <div class="as-label">Perfil</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlRoles" runat="server" DataValueField="ID" DataTextField="Name"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvRoles" runat="server" ControlToValidate="ddlRoles" Display="Dynamic" SetFocusOnError="true" InitialValue="-1"
                                    ErrorMessage="El perfil es requerido" ValidationGroup="UserData" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div id="divUserAppAdmin" runat="server" class="as-field">
                        <div class="as-label">&nbsp;</div>
                        <div class="as-value">
                            <asp:Image ID="imgAppAdmin" runat="server" ImageUrl="~/resources/images/aswf_images/star-yellow-icon.png" 
                                ToolTip="Administrador de Aplicación" />
                        </div>
                    </div>
                    <div class="as-field as-required user">
                        <div class="as-label">Username:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbUser" runat="server" MaxLength="20"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvUser" runat="server" ControlToValidate="txbUser" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Username es requerido" ValidationGroup="UserData" CssClass="as-error-message" ></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field as-required name">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbUserName" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txbUserName" Display="Dynamic" SetFocusOnError="True" 
                                ErrorMessage="El nombre es requerido" ValidationGroup="UserData" CssClass="as-error-message" ></asp:RequiredFieldValidator>
                        </div>
                    </div>  
                    <div class="as-field email">
                        <div class="as-label">Email:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbEmail" runat="server" MaxLength="255"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txbEmail" Display="Dynamic" SetFocusOnError="True" 
                                ErrorMessage="Email inválido" ValidationGroup="UserData" CssClass="as-error-message"
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="as-field">
                        <div class="as-label">Last log in:</div>
                        <div class="as-value"><asp:Label ID="lblUserDateLastLogin" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-field">
                        <div class="as-label">&nbsp;</div>
                        <div class="as-value"><asp:CheckBox ID="chbUserActive" runat="server" Text="Activo" /></div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSaveUser" runat="server" Text="Guardar" ValidationGroup="UserData" CssClass="as-btn-save" OnClick="btnSaveUser_Click" />
                        <asp:Button ID="btnCancelUser" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <asp:Button ID="btnDeleteUser" runat="server" Text="Borrar" Visible="false" CssClass="as-btn-delete" OnClick="btnDeleteUser_Click" />
                        <div class="as-link-buttons">
                            <asp:LinkButton ID="lbtnUserPasswordReset" runat="server" Text="Password reset" OnClick="lbtnUserPasswordReset_Click"></asp:LinkButton>
                            <asp:LinkButton ID="lbtnUserLogout" runat="server" Text="Log out" OnClick="lbtnUserLogout_Click"></asp:LinkButton>
                        </div>
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageUserData" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlPasswordReset" runat="server" Visible="false" CssClass="as-data-area password-reset">
                    <div class="as-title">Password Reset</div>
                    <div class="new-password">
                        Nuevo password:<br /><br />
                        <asp:Label ID="lblNewPassword" runat="server" CssClass="password" ClientIDMode="Static"></asp:Label><br />
                    </div>
                    <div class="as-buttons-area as-align-center">
                        <asp:Button ID="btnPasswordOk" runat="server" Text="OK" CssClass="as-btn-save" />
                        <input type="button" value="Copy" onclick="copyToClipboard('lblNewPassword')" />
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    <//div>
</asp:Content>
<asp:Content ID="Actions" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnAdd" runat="server" Text="Agregar" OnClick="btnAdd_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="security-pages users-panel">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox runat="server" id="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControlUsers" PageSize="20" OnPageChanged="ASPageControlUsers_PageChanged" />
                <asp:DataList ID="dlstUsers" runat="server" CssClass="as-data-grid"
                    OnItemCommand="dlstUsers_ItemCommand">
                    <HeaderStyle CssClass="as-grid-header" />
                    <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                    <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                    <HeaderTemplate>
                        <div class="as-grid-row">
                            <div class="as-grid-column icon"></div>
                            <div class="as-grid-column date">Agregado</div>
                            <div class="as-grid-column user">Username</div>
                            <div class="as-grid-column name">Nombre</div>
                            <div class="as-grid-column email">Email</div>
                            <div class="as-grid-column role">Perfil</div>
                            <div class="as-grid-column as-buttons-area"></div>
                        </div>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                            <div class="as-grid-row">
                                <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                <div class="as-grid-column icon">
                                    <div class="as-label">&nbsp;</div>
                                    <div class="as-value">
                                        <asp:Image ID="imgAppAdmin" runat="server" ImageUrl="~/resources/images/aswf_images/star-yellow-icon.png" 
                                            ToolTip="Administrador de Aplicación" Visible='<%# Eval("AppAdmin") %>' />
                                        <asp:Image ID="imgInactive" runat="server" ImageUrl="~/resources/images/aswf_images/disabled-icon.png" 
                                            ToolTip="Usuario inactivo" Visible='<%# !Convert.ToBoolean(Eval("Active")) %>' />
                                    </div>
                                </div>
                                <div class="as-grid-column date">
                                    <div class="as-label">Agregado:</div>
                                    <div class="as-value">
                                        <asp:Label ID="lblAddedDate" runat="server" Text='<%# Eval("DateAdded", "{0:dd/MMM/yyyy}").ToUpper() %>'></asp:Label>
                                    </div>
                                </div>
                                <div class="as-grid-column user">
                                    <div class="as-label">Username:</div>
                                    <div class="as-value">
                                        <asp:Label ID="lblUser" runat="server" Text='<%# Eval("Username") %>'></asp:Label>
                                    </div>
                                </div>
                                <div class="as-grid-column name">
                                    <div class="as-label">Nombre:</div>
                                    <div class="as-value">
                                        <asp:Label ID="lblUserName" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                    </div>
                                </div>
                                <div class="as-grid-column email">
                                    <div class="as-label">Email:</div>
                                    <div class="as-value">
                                        <asp:Label ID="lblEmail" runat="server" Text='<%# Eval("Email") %>'></asp:Label>
                                    </div>
                                </div>
                                <div class="as-grid-column role">
                                    <div class="as-label">Perfil:</div>
                                    <div class="as-value">
                                        <asp:Label ID="lblRole" runat="server" Text='<%# Eval("RoleName") %>'></asp:Label>
                                    </div>
                                </div>
                                <div class="as-grid-column as-buttons-area">
                                    <asp:Button ID="btnPasswordReset" runat="server" Text="Password" CommandName="PasswordReset" Visible='<%# !Convert.ToBoolean(Eval("SysOwner")) %>' />
                                </div>
                            </div>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:DataList>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
