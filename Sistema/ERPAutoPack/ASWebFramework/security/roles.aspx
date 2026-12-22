<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="roles.aspx.cs" Inherits="ASWebFramework.security.roles" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/roles.png" />
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Perfiles
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="security-pages roles-panel">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlRoleData" runat="server" DefaultButton="btnSaveRole" Visible="false" CssClass="as-data-area">
                    <div class="as-title"><asp:Label ID="lblRoleAddEditTitle" runat="server" Text="Add"></asp:Label> Perfil</div>
                    <div id="divRoleAdmin" runat="server" class="as-field">
                        <div class="as-label">&nbsp;</div>
                        <div class="as-value">
                            <asp:Image ID="imgRoleAdmin" runat="server" ImageUrl="~/resources/images/aswf_images/star-yellow-icon.png" 
                                ToolTip="Perfil Administradores" />
                        </div>
                    </div>
                    <div class="as-field as-required name">
                        <div class="as-label">Nombre perfil:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbRoleName" runat="server" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvRoleName" runat="server" ControlToValidate="txbRoleName" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El nombre del perfil es requerido" ValidationGroup="RoleData" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSaveRole" runat="server" Text="Guardar" ValidationGroup="RoleData" CssClass="as-btn-save" OnClick="btnSaveRole_Click" />
                        <asp:Button ID="btnCancelRole" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <asp:Button ID="btnDeleteRole" runat="server" Text="Borrar" Visible="false" CssClass="as-btn-delete" OnClick="btnDeleteRole_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageRoleData" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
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
    <div class="security-pages roles-panel">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox runat="server" id="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControlRoles" PageSize="20" OnPageChanged="ASPageControlRoles_PageChanged" />
                <asp:DataList ID="dlstRoles" runat="server" CssClass="as-data-grid"
                    OnItemCommand="dlstRoles_ItemCommand">
                    <HeaderStyle CssClass="as-grid-header" />
                    <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                    <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                    <HeaderTemplate>
                        <div class="as-grid-row">
                            <div class="as-grid-column icon"></div>
                            <div class="as-grid-column role-list">Nombre perfil</div>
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
                                            ToolTip="Perfil Administradores" Visible='<%# Eval("Admin") %>' />
                                    </div>
                                </div>
                                <div class="as-grid-column role-list">
                                    <div class="as-label">Nombre perfil:</div>
                                    <div class="as-value">
                                        <asp:Label ID="lblName" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                    </div>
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