<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="vendedores.aspx.cs" Inherits="ASWebFramework.catalogos.vendedores" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/ejecutivos-ventas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Vendedores
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="page-vendedores">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlVendedor" runat="server" CssClass="as-data-area" Visible="false" DefaultButton="btnSaveVendedor">
                    <div class="as-title">Vendedor</div>
                    <div class="as-field nombre as-required">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbVendedorNombre" runat="server" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvVendedorNombre" runat="server" ControlToValidate="txbVendedorNombre" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El nombre es requerido" ValidationGroup="Vendedor" CssClass="as-error-message"></asp:RequiredFieldValidator></div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSaveVendedor" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Vendedor" OnClick="btnSaveVendedor_Click" />
                        <asp:Button ID="btnCancelVendedor" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <asp:Button ID="btnDeleteVendedor" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDeleteVendedor_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageVendedor" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-vendedores">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstVendedores" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstVendedores_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column nombre">Nombre</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column nombre">
                                        <div class="as-label">Nombre</div>
                                        <div class="as-value"><asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label></div>
                                    </div>
                                </div>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
