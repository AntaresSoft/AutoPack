<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="proveedores.aspx.cs" Inherits="ASWebFramework.catalogos.proveedores" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProveedorControl.ascx" TagPrefix="AntaresSoft" TagName="ProveedorControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelAbrirBuscar.ascx" TagPrefix="AntaresSoft" TagName="ASPanelAbrirBuscar" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/proveedores.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Proveedores
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-proveedores">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <AntaresSoft:ProveedorControl runat="server" ID="ProveedorControl" OnUpdated="ProveedorControl_Updated" />
                <AntaresSoft:ASPanelAbrirBuscar runat="server" ID="ASPanelAbrirBuscar" TipoPanel="AbrirBuscador" BotonTodos="true"
                    OnAbrir="ASPanelAbrirBuscar_Abrir" OnBuscar="ASPanelAbrirBuscar_Buscar" />
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstProveedores" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstProveedores_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column icon"></div>
                                <div class="as-grid-column numero">Número</div>
                                <div class="as-grid-column nombre">Nombre</div>
                                <div class="as-grid-column rfc">RFC</div>
                                <div class="as-grid-column telefono">Teléfono</div>
                                <div class="as-grid-column correo">Correo</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column icon">
                                        <div class="as-label">&nbsp;</div>
                                        <div class="as-value">
                                            <asp:Image ID="imgInactive" runat="server" ImageUrl="~/resources/images/aswf_images/disabled-icon.png" 
                                                ToolTip="Inactivo" Visible='<%# !Convert.ToBoolean(Eval("Activo")) %>' />
                                        </div>
                                    </div>
                                    <div class="as-grid-column numero">
                                        <div class="as-label">Número:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblNumero" runat="server" Text='<%# Eval("Numero") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column nombre">
                                        <div class="as-label">Nombre:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column rfc">
                                        <div class="as-label">RFC:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblRFC" runat="server" Text='<%# Eval("RFC") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column telefono">
                                        <div class="as-label">Telefono:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblTelefono" runat="server" Text='<%# Eval("Direccion.Telefono") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column correo">
                                        <div class="as-label">Correo:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblCorreo" runat="server" Text='<%# Eval("Direccion.Correo") %>'></asp:Label>
                                        </div>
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
