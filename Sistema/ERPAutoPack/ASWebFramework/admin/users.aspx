<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="users.aspx.cs" Inherits="ASWebFramework.admin.users" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/users.png" />
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Users Administration
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="admin-panel admin-users">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <ContentTemplate>
                <div class="users-panel">
                    <asp:Panel ID="pnlUserData" runat="server" DefaultButton="btnSaveUser" Visible="false" CssClass="as-data-area">
                        <div class="as-title"><asp:Label ID="lblUserAddEditTitle" runat="server" Text="Add"></asp:Label> User</div>
                        <div class="as-field">
                            <div class="as-label">User Role:</div>
                            <div class="as-value">
                                <asp:RadioButtonList ID="rbtnlAppRole" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnlAppRole_SelectedIndexChanged"></asp:RadioButtonList>
                            </div>
                        </div>
                        <div id="divUserRole" runat="server" class="as-field as-required">
                            <div class="as-field">
                                <div class="as-label">Role</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlRoles" runat="server" DataValueField="ID" DataTextField="Name"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvRoles" runat="server" ControlToValidate="ddlRoles" Display="Dynamic" SetFocusOnError="true" InitialValue="-1"
                                        ErrorMessage="The role is required" ValidationGroup="UserData" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div id="divUserAppAdmin" runat="server" class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value">
                                <asp:Image ID="imgAppAdmin" runat="server" ImageUrl="~/resources/images/aswf_images/star-yellow-icon.png" 
                                    ToolTip="Application Administrator" />
                            </div>
                        </div>
                        <div class="as-field as-required user">
                            <div class="as-label">Username:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbUser" runat="server" MaxLength="20"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUser" runat="server" ControlToValidate="txbUser" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Username is required" ValidationGroup="UserData" CssClass="as-error-message" ></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field as-required name">
                            <div class="as-label">Name:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbUserName" runat="server" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txbUserName" Display="Dynamic" SetFocusOnError="True" 
                                    ErrorMessage="The name is required" ValidationGroup="UserData" CssClass="as-error-message" ></asp:RequiredFieldValidator>
                            </div>
                        </div>  
                        <div class="as-field email">
                            <div class="as-label">Email:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbEmail" runat="server" MaxLength="255"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txbEmail" Display="Dynamic" SetFocusOnError="True" 
                                    ErrorMessage="Invalid email address" ValidationGroup="UserData" CssClass="as-error-message"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Last log in:</div>
                            <div class="as-value"><asp:Label ID="lblUserDateLastLogin" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value"><asp:CheckBox ID="chbUserActive" runat="server" Text="Active" /></div>
                        </div>
                        <div class="as-buttons-area">
                            <div class="required-fields-note"><span class="indicator">*</span> Required fields</div>
                            <asp:Button ID="btnSaveUser" runat="server" Text="Save" ValidationGroup="UserData" CssClass="as-btn-save" OnClick="btnSaveUser_Click" />
                            <asp:Button ID="btnCancelUser" runat="server" Text="Cancel" CssClass="as-btn-cancel" />
                            <asp:Button ID="btnDeleteUser" runat="server" Text="Delete" Visible="false" CssClass="as-btn-delete" OnClick="btnDeleteUser_Click" />
                            <div class="as-link-buttons">
                                <asp:LinkButton ID="lbtnUserPasswordReset" runat="server" Text="Password reset" OnClick="lbtnUserPasswordReset_Click"></asp:LinkButton>
                                <asp:LinkButton ID="lbtnUserLogout" runat="server" Text="Log out" OnClick="lbtnUserLogout_Click"></asp:LinkButton>
                            </div>
                            <div class="as-link-buttons">
                                <asp:LinkButton ID="lbtnSetAppAdmin" runat="server" Text="Set as application administrator" OnClick="lbtnSetAppAdmin_Click"></asp:LinkButton>
                            </div>
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageUserData" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlPasswordReset" runat="server" Visible="false" CssClass="as-data-area password-reset">
                        <div class="as-title">Password Reset</div>
                        <div class="new-password">
                            New password:<br /><br />
                            <asp:Label ID="lblNewPassword" runat="server" CssClass="password" ClientIDMode="Static"></asp:Label><br />
                        </div>
                        <div class="as-buttons-area as-align-center">
                            <asp:Button ID="btnPasswordOk" runat="server" Text="OK" CssClass="as-btn-save" />
                            <input type="button" value="Copy" onclick="copyToClipboard('lblNewPassword')" />
                        </div>
                    </asp:Panel>
                </div>
                <div class="roles-panel">
                    <asp:Panel ID="pnlRoleData" runat="server" DefaultButton="btnSaveRole" Visible="false" CssClass="as-data-area">
                        <div class="as-title"><asp:Label ID="lblRoleAddEditTitle" runat="server" Text="Add"></asp:Label> Role</div>
                        <div id="divRoleAdmin" runat="server" class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value">
                                <asp:Image ID="imgRoleAdmin" runat="server" ImageUrl="~/resources/images/aswf_images/star-yellow-icon.png" 
                                    ToolTip="Administrators Role" />
                            </div>
                        </div>
                        <div class="as-field as-required name">
                            <div class="as-label">Role name:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbRoleName" runat="server" MaxLength="100"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvRoleName" runat="server" ControlToValidate="txbRoleName" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="The role name is required" ValidationGroup="RoleData" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <div class="required-fields-note"><span class="indicator">*</span> Required fields</div>
                            <asp:Button ID="btnSaveRole" runat="server" Text="Save" ValidationGroup="RoleData" CssClass="as-btn-save" OnClick="btnSaveRole_Click" />
                            <asp:Button ID="btnCancelRole" runat="server" Text="Cancel" CssClass="as-btn-cancel" />
                            <asp:Button ID="btnDeleteRole" runat="server" Text="Delete" Visible="false" CssClass="as-btn-delete" OnClick="btnDeleteRole_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageRoleData" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Actions" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
            <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="admin-panel admin-users">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox runat="server" id="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
                <AntaresSoft:ASTabs runat="server" id="Tabs" OnSelected="Tabs_Selected" />
                <div id="divPanelUsers" runat="server" class="users-panel">
                    <AntaresSoft:ASPageControl runat="server" ID="ASPageControlUsers" PageSize="20" OnPageChanged="ASPageControlUsers_PageChanged" />
                    <asp:DataList ID="dlstUsers" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstUsers_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column icon"></div>
                                <div class="as-grid-column date">Added</div>
                                <div class="as-grid-column user">User</div>
                                <div class="as-grid-column email">Email</div>
                                <div class="as-grid-column role">User type</div>
                                <div class="as-grid-column role">Role</div>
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
                                            <asp:Image ID="imgSysOwner" runat="server" ImageUrl="~/resources/images/aswf_images/star-blue-icon.png" 
                                                ToolTip="System Owner" Visible='<%# Eval("SysOwner") %>' />
                                            <asp:Image ID="imgAppAdmin" runat="server" ImageUrl="~/resources/images/aswf_images/star-yellow-icon.png" 
                                                ToolTip="Application Administrator" Visible='<%# Eval("AppAdmin") %>' />
                                            <asp:Image ID="imgInactive" runat="server" ImageUrl="~/resources/images/aswf_images/disabled-icon.png" 
                                                ToolTip="Inactive user" Visible='<%# !Convert.ToBoolean(Eval("Active")) %>' />
                                        </div>
                                    </div>
                                    <div class="as-grid-column date">
                                        <div class="as-label">Added:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblAddedDate" runat="server" Text='<%# Eval("DateAdded", "{0:dd/MMM/yyyy}").ToUpper() %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column user">
                                        <div class="as-label">User:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblUser" runat="server" Text='<%# Eval("Username") %>'></asp:Label><br />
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
                                        <div class="as-label">User type:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblAppRole" runat="server" Text='<%# Eval("AppRole.Name") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column role">
                                        <div class="as-label">Role:</div>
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
                </div>
                <div id="divPanelRoles" runat="server" class="roles-panel">
                    <AntaresSoft:ASPageControl runat="server" ID="ASPageControlRoles" PageSize="20" OnPageChanged="ASPageControlRoles_PageChanged" />
                    <asp:DataList ID="dlstRoles" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstRoles_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column icon"></div>
                                <div class="as-grid-column role-list">Role name</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                                    <div class="as-grid-column icon">
                                        <div class="as-label">&nbsp;</div>
                                        <div class="as-value">
                                            <asp:Image ID="imgAdminRole" runat="server" ImageUrl="~/resources/images/aswf_images/star-yellow-icon.png" 
                                                ToolTip="Administrators Role" Visible='<%# Eval("Admin") %>' />
                                        </div>
                                    </div>
                                    <div class="as-grid-column role-list">
                                        <div class="as-label">Role name:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblName" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
                <div id="divPanelPermissions" runat="server" class="permissions-panel">
                    <div class="as-data-area">
                        <div class="as-data-spacer"></div>
                        <div class="as-field">
                            <div class="as-label">Set permissions by:</div>
                            <div class="as-value">
                                <asp:RadioButtonList ID="rbtnlPermissionsBy" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnlPermissionsBy_SelectedIndexChanged">
                                    <asp:ListItem Text="Role" Value="Role" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="User" Value="User"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div id="divPermissionsByRole" runat="server" class="as-field">
                            <div class="as-label">Role:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlPermissionsRoles" runat="server" DataValueField="ID" DataTextField="Name"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlPermissionsBy_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                        <div id="divPermissionsByUser" runat="server" visible="false">
                            <div class="as-field">
                                <div class="as-label">User:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlPermissionsUsers" runat="server" DataValueField="ID" DataTextField="Username"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlPermissionsBy_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">User's role:</div>
                                <div class="as-value"><asp:Label ID="lblPermissionsUsersRole" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="as-field">
                            <div class="as-buttons-area">
                                <asp:Button ID="btnSavePermissions" runat="server" Text="Save" Enabled="false" CssClass="as-btn-save" OnClick="btnSavePermissions_Click" />
                                <asp:Button ID="btnResetPermissions" runat="server" Text="Reset" Enabled="false" CssClass="as-btn-cancel" OnClick="btnResetPermissions_Click" />
                                <asp:Button ID="btnDefaultPermissions" runat="server" Text="Default" Enabled="false" OnClick="btnDefaultPermissions_Click" />
                            </div>
                            <div class="as-buttons-area">
                                <asp:Button ID="btnDenyAll" runat="server" Text="Deny all" Enabled="false" CommandName="Deny" OnClick="btnDenyAllowAll_Click" />
                                <asp:Button ID="btnAllowAll" runat="server" Text="Allow all" Enabled="false" CommandName="Allow" OnClick="btnDenyAllowAll_Click" />
                            </div>
                        </div>
                        <div class="as-data-spacer"></div>
                    </div>
                    <div class="permissions-panel-list">
                        <div class="permissions-panel-header">
                            <div class="permission-row">
                                <div class="permission-name">Options</div>
                                <div id="divRoleAccess" runat="server" visible="false" class="permission-role-access">Role Access</div>
                                <div class="permission-access">Access</div>
                            </div>
                        </div>
                        <div class="permissions-panel-options">
                            <asp:Repeater ID="repPermissions" runat="server">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfldOptionID" runat="server" Value='<%# Eval("OptionID") %>' />
                                    <div class='permission-row <%# Convert.ToBoolean(Eval("IsLabel")) ? "permission-label" : Convert.ToBoolean(Eval("IsMenuSection")) ? "menu-section" : "" %>'>
                                        <div class="permission-name"><asp:Label ID="lblOptionName" runat="server" Text='<%# Eval("Name") %>'></asp:Label></div>
                                        <div id="divPermissionRoleAccess" runat="server" class="permission-role-access" visible='<%# ShowRoleAccess %>'>
                                            <asp:Image ID="imgAccess" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" ToolTip="Has role access"
                                                Visible='<%# !Convert.ToBoolean(Eval("IsLabel")) && Convert.ToString(Eval("RoleAccess")) == "True" %>' />
                                            <asp:Image ID="imgNoAccess" runat="server" ImageUrl="~/resources/images/aswf_images/inactive-icon.png" ToolTip="No role access"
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
