<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="inventario.aspx.cs" Inherits="ASWebFramework.inventario.inventario" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/inventario.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Consulta de Inventario
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="page-inventarios page-inventario">
        <asp:UpdatePanel ID="upPopupWindow" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlConsulta" runat="server" Visible="false" CssClass="as-data-area">
                    <div class="as-title">Consulta Existencia</div>
                    <div class="as-field">
                        <div class="as-label">Almacén:</div>
                        <div class="as-value"><asp:Label ID="lblConsultaAlmacen" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-field">
                        <div class="as-label">Localidad:</div>
                        <div class="as-value"><asp:Label ID="lblConsultaLocalidad" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-field">
                        <div class="as-label">Código:</div>
                        <div class="as-value"><asp:Label ID="lblConsultaProductoCodigo" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-field">
                        <div class="as-label">Descripción:</div>
                        <div class="as-value"><asp:Label ID="lblConsultaProductoNombre" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-field">
                        <div class="as-label">Cantidad:</div>
                        <div class="as-value">
                            <asp:Label ID="lblConsultaCantidad" runat="server"></asp:Label>
                            <asp:Label ID="lblConsultaUnidadMedida" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnAjusteConsulta" runat="server" Text="Ajuste" OnClick="btnAjusteConsulta_Click" />
                        <asp:Button ID="btnCerrarConsulta" runat="server" Text="Cerrar" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageConsulta" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlAjusteInventario" runat="server" Visible="false" CssClass="as-data-area" DefaultButton="btnAplicarAjuste">
                    <div class="as-title">Ajuste de Inventario</div>
                    <div class="as-field">
                        <div class="as-label">Cantidad actual:</div>
                        <div class="as-value">
                            <asp:Label ID="lblAjusteCantidadActual" runat="server"></asp:Label>
                            <asp:Label ID="lblAjusteUnidadMedidaActual" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="as-field numerico">
                        <div class="as-label">Nueva cantidad:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbAjusteCantidad" runat="server"></asp:TextBox>
                            <asp:Label ID="lblAjusteUnidadMedida" runat="server"></asp:Label>
                            <div class="as-input-notes">Ingrese la nueva cantidad de inventario</div>
                            <asp:RequiredFieldValidator ID="rfvAjusteCantidad" runat="server" ControlToValidate="txbAjusteCantidad" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Ingresa la cantidad" ValidationGroup="Ajuste" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revAjusteCantidad" runat="server" ControlToValidate="txbAjusteCantidad" Display="Dynamic" SetFocusOnError="True" 
                                ErrorMessage="Valor inválido" ValidationGroup="Ajuste" CssClass="as-error-message"
                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnAplicarAjuste" runat="server" Text="Aplicar ajuste" CssClass="as-btn-save" ValidationGroup="Ajuste" OnClick="btnAplicarAjuste_Click" />
                        <asp:Button ID="btnAjusteCancelar" runat="server" Text="Cerrar" CssClass="as-btn-cancel" OnClick="btnAjusteCancelar_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageAjuste" runat="server"></asp:Label>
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
            <asp:Button ID="btnImportar" runat="server" Text="Importar" OnClick="btnImportar_Click" Visible="false" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-inventarios page-inventario">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <div class="as-data-area as-filters-panel">
                    <div class="as-data-section">
                        <div class="as-field consultar-por">
                            <div class="as-label">Consulta por:</div>
                            <div class="as-value">
                                <asp:RadioButtonList ID="rbtnlConsultaPor" runat="server" RepeatDirection="Horizontal" 
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnlConsultaPor_SelectedIndexChanged">
                                    <asp:ListItem Text="Almacén" Value="Almacen" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Producto" Value="Producto"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                    </div>
                    <div id="divConsultaAlmacen" runat="server">
                        <div class="as-data-section">
                            <div class="as-field">
                                <div class="as-label">Almacen:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlAlmacenes" runat="server" DataTextField="Nombre" DataValueField="ID"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlAlmacenes_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Localidad:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlLocalidades" runat="server" DataTextField="Nombre" DataValueField="ID"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlLocalidades_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:Panel ID="pnlConsultaProducto" runat="server" Visible="false" DefaultButton="btnConsultarProducto">
                        <div class="as-data-section">
                            <div class="as-field codigo">
                                <div class="as-label">Producto:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbProductoCodigo" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvProductoCodigo" runat="server" ControlToValidate="txbProductoCodigo" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Ingrese el código" ValidationGroup="ConsultaProducto" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-buttons-area">
                                <asp:Button ID="btnConsultarProducto" runat="server" Text="Consultar" ValidationGroup="ConsultaProducto" OnClick="btnConsultarProducto_Click" />
                            </div>
                        </div>
                        <div class="as-field codigo">
                            <div id="divProductoInfo" runat="server" visible="false" class="as-data-section info-producto as-container-panel">
                                <div class="as-container-panel-horizontal">
                                    <div class="as-field">
                                        <div class="as-label">Código:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoCodigo" runat="server"></asp:Label></div>
                                    </div>
                                    <div class="as-field">
                                        <div class="as-label">Nombre:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoNombre" runat="server"></asp:Label></div>
                                    </div>
                                    <div class="as-field unidad-medida">
                                        <div class="as-label">UM:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoUM" runat="server"></asp:Label></div>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Cantidad:</div>
                                    <div class="as-value">
                                        <asp:Repeater ID="repProductoCantidad" runat="server">
                                            <ItemTemplate>
                                                <div><asp:Label ID="lblProductoCantidad" runat="server" Text='<%# Eval("Cantidad") %>'></asp:Label> <asp:Label ID="lblProductoCantidadUM" runat="server" Text='<%# Eval("UM") %>'></asp:Label></div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstInventario" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstInventario_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column codigo">Código</div>
                                <div class="as-grid-column nombre">Nombre</div>
                                <div class="as-grid-column numerico">Cantidad</div>
                                <div class="as-grid-column unidad-medida">UM</div>
                                <div class="as-grid-column importe">Costo<br />Unitario</div>
                                <div class="as-grid-column importe">Costo<br />Total</div>
                                <div class="as-grid-column moneda">&nbsp;</div>
                                <div class="as-grid-column almacen">Almacen</div>
                                <div class="as-grid-column localidad">Localidad</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldAlmacenID" runat="server" Value='<%# Eval("AlmacenID") %>'></asp:HiddenField>
                                    <asp:HiddenField ID="hfldLocalidadID" runat="server" Value='<%# Eval("LocalidadID") %>'></asp:HiddenField>
                                    <asp:HiddenField ID="hfldProductoID" runat="server" Value='<%# Eval("ProductoID") %>'></asp:HiddenField>
                                    <div class="as-grid-column codigo">
                                        <div class="as-label">Código:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoCodigo" runat="server" Text='<%# Eval("ProductoCodigo") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column nombre">
                                        <div class="as-label">Nombre:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoNombre" runat="server" Text='<%# Eval("ProductoNombre") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column numerico">
                                        <div class="as-label">Cantidad:</div>
                                        <div class="as-value"><asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("Cantidad", "{0:#,##0.####}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column unidad-medida">
                                        <div class="as-label">UM:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoUM" runat="server" Text='<%# Eval("UnidadMedida") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Costo Unitario:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblCostoUnitario" runat="server" Text='<%# Eval("CostoUnitario", "{0:#,##0.00##}") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Costo Total:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblCostoTotal" runat="server" Text='<%# Eval("CostoTotal", "{0:#,##0.00##}") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column moneda">
                                        <div class="as-label">&nbsp;</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("Moneda") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column almacen">
                                        <div class="as-label">Almacen:</div>
                                        <div class="as-value"><asp:Label ID="lblAlmacen" runat="server" Text='<%# Eval("Almacen") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column localidad">
                                        <div class="as-label">Localidad:</div>
                                        <div class="as-value"><asp:Label ID="lblLocalidad" runat="server" Text='<%# Eval("Localidad") %>'></asp:Label></div>
                                    </div>
                                </div>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:DataList>
                    <div id="divExistenciaCostos" runat="server" visible="false" class="as-data-area">
                        <div class="as-data-spacer"></div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnVerExistenciaCostos" runat="server" Text="Ver existencia por costos" OnClick="btnVerExistenciaCostos_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageExistenciaCostos" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div id="divExistenciaCostosLista" runat="server">
                            <AntaresSoft:ASPageControl runat="server" ID="ASPageControlHistorialCostos" PageSize="10" OnPageChanged="ASPageControlHistorialCostos_PageChanged" />
                            <asp:DataList ID="dlstExistenciaCostos" runat="server" CssClass="as-data-grid"
                                OnItemCommand="dlstExistenciaCostos_ItemCommand">
                                <HeaderStyle CssClass="as-grid-header" />
                                <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                                <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                                <HeaderTemplate>
                                    <div class="as-grid-row">
                                        <div class="as-grid-column fecha">Fecha</div>
                                        <div class="as-grid-column almacen">Almacen</div>
                                        <div class="as-grid-column importe">Costo</div>
                                        <div class="as-grid-column moneda">&nbsp;</div>
                                        <div class="as-grid-column numerico">Cantidad</div>
                                        <div class="as-grid-column unidad-medida">UM</div>
                                    </div>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                        <div class="as-grid-row">
                                            <asp:HiddenField ID="hfldExistenciaCostoID" runat="server" Value='<%# Eval("ExistenciaCostoID") %>'></asp:HiddenField>
                                            <div class="as-grid-column fecha">
                                                <div class="as-label">Fecha:</div>
                                                <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Convert.ToDateTime(Eval("Fecha"))) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column almacen">
                                                <div class="as-label">Almacen:</div>
                                                <div class="as-value"><asp:Label ID="lblAlmacen" runat="server" Text='<%# Eval("Almacen") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column importe">
                                                <div class="as-label">Costo:</div>
                                                <div class="as-value"><asp:Label ID="lblCosto" runat="server" Text='<%# Eval("Costo", "{0:#,##0.00}") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column moneda">
                                                <div class="as-label">Moneda:</div>
                                                <div class="as-value"><asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("MonedaClave") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column numerico">
                                                <div class="as-label">Cantidad:</div>
                                                <div class="as-value"><asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("Cantidad", "{0:#,##0.####}") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column unidad-medida">
                                                <div class="as-label">UM:</div>
                                                <div class="as-value"><asp:Label ID="lblUnidadMedida" runat="server" Text='<%# Eval("UnidadMedida") %>'></asp:Label></div>
                                            </div>
                                        </div>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
