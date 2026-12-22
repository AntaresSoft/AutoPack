<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="productos_bajo_minimo.aspx.cs" Inherits="ASWebFramework.inventario.productos_bajo_minimo" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/productos-bajo-min.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Productos Bajo el Mínimo
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnReporte" />
        </Triggers>
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-inventarios page-inventario">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstInventario" runat="server" CssClass="as-data-grid">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column codigo">Código</div>
                                <div class="as-grid-column nombre">Descripción</div>
                                <div class="as-grid-column unidad-medida">UM</div>
                                <div class="as-grid-column numerico">Existencia</div>
                                <div class="as-grid-column numerico">Mínimo</div>
                                <div class="as-grid-column numerico">Máximo</div>
                                <div class="as-grid-column numerico">En Orden</div>
                                <div class="as-grid-column numerico">Cantidad Sugerida</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class='as-grid-row <%# !Convert.ToBoolean(Eval("Reordenar")) && Convert.ToBoolean(Eval("PorRecibir")) ? "text-yellow" : "" %>'>
                                <div class="as-grid-column codigo">
                                    <div class="as-label">Código:</div>
                                    <div class="as-value"><asp:Label ID="lblProductoCodigo" runat="server" Text='<%# Eval("ProductoCodigo") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column nombre">
                                    <div class="as-label">Descripción:</div>
                                    <div class="as-value"><asp:Label ID="lblProductoNombre" runat="server" Text='<%# Eval("ProductoNombre") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column unidad-medida">
                                    <div class="as-label">UM:</div>
                                    <div class="as-value"><asp:Label ID="lblProductoUM" runat="server" Text='<%# Eval("UnidadMedida") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column numerico">
                                    <div class="as-label">Existencia:</div>
                                    <div class="as-value"><asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("Cantidad", "{0:#,##0.####}") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column numerico">
                                    <div class="as-label">Mínimo:</div>
                                    <div class="as-value"><asp:Label ID="lblMinimo" runat="server" Text='<%# Eval("Minimo", "{0:#,##0.####}") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column numerico">
                                    <div class="as-label">Máximos:</div>
                                    <div class="as-value"><asp:Label ID="lblMaximo" runat="server" Text='<%# Eval("Maximo", "{0:#,##0.####}") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column numerico">
                                    <div class="as-label">En Orden:</div>
                                    <div class="as-value"><asp:Label ID="lblEnOrden" runat="server" Text='<%# Eval("EnOrden", "{0:#,##0.####}") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column numerico">
                                    <div class="as-label">Cantidad Sugerida:</div>
                                    <div class="as-value"><asp:Label ID="lblReorden" runat="server" Text='<%# Eval("CantidadReorden", "{0:#,##0.####}") %>'></asp:Label></div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
