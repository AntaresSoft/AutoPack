<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="permissions.aspx.cs" Inherits="ASWebFramework.security.permissions" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/permissions.png" />
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Accesos
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Actions" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="security-pages">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox runat="server" id="MessageBox" />
                <div id="divPanelPermissions" runat="server" class="permissions-panel">
                    <div class="as-data-area">
                        <div class="as-data-spacer"></div>
                        <div class="as-field">
                            <div class="as-label">Establecer permisos por:</div>
                            <div class="as-value">
                                <asp:RadioButtonList ID="rbtnlPermissionsBy" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnlPermissionsBy_SelectedIndexChanged">
                                    <asp:ListItem Text="Perfil" Value="Role" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Usuario" Value="User"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div id="divPermissionsByRole" runat="server" class="as-field">
                            <div class="as-label">Perfil:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlPermissionsRoles" runat="server" DataValueField="ID" DataTextField="Name"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlPermissionsBy_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                        <div id="divPermissionsByUser" runat="server" visible="false">
                            <div class="as-field">
                                <div class="as-label">Usuario:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlPermissionsUsers" runat="server" DataValueField="ID" DataTextField="Username"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlPermissionsBy_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Perfil del usuario:</div>
                                <div class="as-value"><asp:Label ID="lblPermissionsUsersRole" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="as-field">
                            <div class="as-buttons-area">
                                <asp:Button ID="btnSavePermissions" runat="server" Text="Guardar" Enabled="false" CssClass="as-btn-save" OnClick="btnSavePermissions_Click" />
                                <asp:Button ID="btnResetPermissions" runat="server" Text="Reset" Enabled="false" CssClass="as-btn-cancel" OnClick="btnResetPermissions_Click" />
                                <asp:Button ID="btnDefaultPermissions" runat="server" Text="Default" Enabled="false" OnClick="btnDefaultPermissions_Click" />
                            </div>
                            <div class="as-buttons-area">
                                <asp:Button ID="btnDenyAll" runat="server" Text="Negar todos" Enabled="false" CommandName="Deny" OnClick="btnDenyAllowAll_Click" />
                                <asp:Button ID="btnAllowAll" runat="server" Text="Permitir todos" Enabled="false" CommandName="Allow" OnClick="btnDenyAllowAll_Click" />
                            </div>
                        </div>
                        <div class="as-data-spacer"></div>
                    </div>
                    <div class="permissions-panel-list">
                        <div class="permissions-panel-header">
                            <div class="permission-row">
                                <div class="permission-name">Opciones</div>
                                <div id="divRoleAccess" runat="server" visible="false" class="permission-role-access">Acceso Perfil</div>
                                <div class="permission-access">Acceso</div>
                            </div>
                        </div>
                        <div class="permissions-panel-options">
                            <asp:Repeater ID="repPermissions" runat="server">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfldOptionID" runat="server" Value='<%# Eval("OptionID") %>' />
                                    <div class='permission-row <%# Convert.ToBoolean(Eval("IsLabel")) ? "permission-label" : Convert.ToBoolean(Eval("IsMenuSection")) ? "menu-section" : "" %>'>
                                        <div class="permission-name"><asp:Label ID="lblOptionName" runat="server" Text='<%# Eval("Name") %>'></asp:Label></div>
                                        <div id="divPermissionRoleAccess" runat="server" class="permission-role-access" visible='<%# ShowRoleAccess %>'>
                                            <asp:Image ID="imgAccess" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" ToolTip="Perfil tiene acceso"
                                                Visible='<%# !Convert.ToBoolean(Eval("IsLabel")) && Convert.ToString(Eval("RoleAccess")) == "True" %>' />
                                            <asp:Image ID="imgNoAccess" runat="server" ImageUrl="~/resources/images/aswf_images/inactive-icon.png" ToolTip="Perfil no tiene acceso"
                                                Visible='<%# !Convert.ToBoolean(Eval("IsLabel")) && Convert.ToString(Eval("RoleAccess")) == "False" %>' />
                                        </div>
                                        <div class="permission-access">
                                            <asp:RadioButtonList ID="rbtnlAccess" runat="server" RepeatDirection="Horizontal" Enabled='<%# !Convert.ToBoolean(Eval("ReadOnly")) %>'
                                                Visible='<%# !Convert.ToBoolean(Eval("IsLabel")) %>' 
                                                SelectedIndex='<%# Convert.ToString(Eval("Access")) == "False" ? 0 : Convert.ToString(Eval("Access")) == "True" ? 1 : -1 %>'>
                                                <asp:ListItem Text="Deny" Value="False"></asp:ListItem>
                                                <asp:ListItem Text="Allow" Value="True"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>