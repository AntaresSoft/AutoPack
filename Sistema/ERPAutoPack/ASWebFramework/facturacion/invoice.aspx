<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="invoice.aspx.cs" Inherits="ASWebFramework.facturacion.invoice" %>
<%@ Register Src="~/UserControls/ASUserControls/ASHoraTextBox.ascx" TagPrefix="AntaresSoft" TagName="ASHoraTextBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProducto.ascx" TagPrefix="uc1" TagName="BuscarProducto" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProductoControl.ascx" TagPrefix="uc1" TagName="ProductoControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProductoSAT.ascx" TagPrefix="uc1" TagName="BuscarProductoSAT" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarUnidadMedidaSAT.ascx" TagPrefix="uc1" TagName="BuscarUnidadMedidaSAT" %>
<%@ Register Src="~/UserControls/CustomControls/SeleccionarClienteControl.ascx" TagPrefix="uc1" TagName="SeleccionarClienteControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<%@ Register Src="~/UserControls/CustomControls/ProcesarInventarioControl.ascx" TagPrefix="AntaresSoft" TagName="ProcesarInventarioControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/TerminosCondicionesControl.ascx" TagPrefix="uc1" TagName="TerminosCondicionesControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/UnidadMedidaControl.ascx" TagPrefix="AntaresSoft" TagName="UnidadMedidaControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/DireccionControl.ascx" TagPrefix="AntaresSoft" TagName="DireccionControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/facturas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Invoice
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirProforma" />
            <asp:PostBackTrigger ControlID="btnImprimirInvoice" />
        </Triggers>
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnImprimirProforma" runat="server" Text="Proforma Invoice" CommandName="Proforma" OnClick="btnImprimir_Click" />
            <asp:Button ID="btnImprimirInvoice" runat="server" Text="Invoice" CommandName="Invoice" OnClick="btnImprimir_Click" />
            <asp:Button ID="btnEnviar" runat="server" Text="Enviar correo" OnClick="btnEnviar_Click" Visible="false" />
            <asp:Button ID="btnProcesarInventario" runat="server" Text="Procesar Inventario" OnClick="btnProcesarInventario_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-delete" OnClick="btnCancelar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-comprobantes page-factura page-header-detail">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <uc1:ProductoControl runat="server" ID="ProductoControl" OnSaved="ProductoControl_Saved" />
                <uc1:SeleccionarClienteControl runat="server" ID="SeleccionarClienteControl" OnClienteSeleccionado="SeleccionarClienteControl_ClienteSeleccionado" 
                    OnNuevoCliente="SeleccionarClienteControl_NuevoCliente" />
                <uc1:ClienteControl runat="server" ID="ClienteControl" OnSaved="ClienteControl_Saved" OnCanceled="ClienteControl_Canceled" />
                <AntaresSoft:DireccionControl runat="server" ID="DireccionControl" OnSaved="DireccionControl_Saved" />
                <AntaresSoft:ProcesarInventarioControl runat="server" ID="ProcesarInventarioControl" OnProcesarInventario="ProcesarInventarioControl_ProcesarInventario" />
                <uc1:TerminosCondicionesControl runat="server" id="TerminosCondicionesControl" TipoTerminoCondicion="Factura" />
                <AntaresSoft:UnidadMedidaControl runat="server" ID="UnidadMedidaControl" OnUpdated="UnidadMedidaControl_Updated" />
                <asp:Panel ID="pnlHeader" runat="server" CssClass="as-data-header comprobanteEncabezado" DefaultButton="btnSaveHeader">
                    <div class="as-data-area">
                        <div class="as-field emisor">
                            <div class="as-label">Emisor:</div>
                            <div class="as-value"><asp:Label ID="lblEmpresa" runat="server"></asp:Label></div>
                        </div>
                        <div class="fecha-folio">
                            <div class="as-field fecha">
                                <div class="as-label">Fecha:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblFecha" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbFecha" runat="server" TextMode="Date"></asp:TextBox>
                                    <AntaresSoft:ASHoraTextBox runat="server" ID="htxbFecha" MostrarSegundos="true" />
                                </div>
                            </div>
                            <div class="as-field folio">
                                <div class="as-label">Folio:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblFacturaNumero" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="as-field cliente">
                            <asp:HiddenField ID="hfldClienteCorreo" runat="server" />
                            <div class="as-label">Cliente:</div>
                            <div class="as-value">
                                <asp:Label ID="lblCliente" runat="server"></asp:Label>
                                <div id="divCambiarCliente" runat="server"><asp:LinkButton ID="lbtnCambiarCliente" runat="server" Text="Cambiar cliente" CssClass="link"
                                    OnClick="lbtnCambiarCliente_Click"></asp:LinkButton></div>
                            </div>
                        </div>
                        <div class="as-field direccion-envio icon-button">
                            <div class="as-label">Dirección de envío:</div>
                            <div class="as-value">
                                <asp:Label ID="lblDireccionEnvio" runat="server"></asp:Label>
                                <asp:DropDownList ID="ddlDireccionEnvio" runat="server" DataTextField="DireccionCompleta" DataValueField="ID"></asp:DropDownList>
                                <asp:ImageButton ID="ibtnAgregarDireccion" runat="server" ImageUrl="~/resources/images/add-icon.png" ToolTip="Agregar"
                                    OnClick="ibtnAgregarDireccion_Click"/>
                            </div>
                        </div>
                        <div>
                            <div class="as-field moneda">
                                <div class="as-label">Moneda:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblMoneda" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave" 
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="as-field tipo-cambio">
                                <asp:HiddenField ID="hfldTipoCambio" runat="server" />
                                <div class="as-label">Tipo Cambio:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblTipoCambio" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbTipoCambio" runat="server" Text="1" Enabled="false"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" ValidationGroup="Encabezado" CssClass="as-error-message"
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field orden-compra">
                                <div class="as-label">Orden de Compra:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblOrdenCompra" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbOrdenCompraFactura" runat="server" MaxLength="100"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="as-field nota">
                            <div class="as-label">Nota:</div>
                            <div class="as-value">
                                <asp:Label ID="lblNota" runat="server"></asp:Label>
                                <asp:TextBox ID="txbNota" runat="server" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-field comp-estatus">
                            <div class="as-label">Estatus:</div>
                            <div class="as-value">
                                <asp:Label ID="lblEstatus" runat="server"></asp:Label>
                                <asp:Image ID="imgAplicarInventario" runat="server" ImageUrl="~/resources/images/inv-no-procesado.png" ToolTip="Inventario Pendiente" />
                                <asp:Image ID="imgInventarioProcesado" runat="server" ImageUrl="~/resources/images/inv-procesado.png" ToolTip="Inventario Procesado" />
                            </div>
                        </div>
                        <div id="divDatosCancelacion" runat="server" class="datos-cancelacion">
                            <div class="as-field fecha">
                                <div class="as-label">Fecha cancelación:</div>
                                <div class="as-value"><asp:Label ID="lblFechaCancelacion" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="datos-usuarios">
                            <div id="divCanceladaPor" runat="server" class="as-field">
                                <div class="as-label">Cancelada por:</div>
                                <div class="as-value"><asp:Label ID="lblUsuarioCancela" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="totales">
                            <div class="as-field importe">
                                <div class="as-label">Subtotal:</div>
                                <div class="as-value"><asp:Label ID="lblSubtotal" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field importe">
                                <div class="as-label">Descuento:</div>
                                <div class="as-value"><asp:Label ID="lblDescuento" runat="server"></asp:Label></div>
                            </div>
                            <div id="divTaxExempt" runat="server" class="as-field">
                                <div class="as-label"><asp:CheckBox ID="chbTaxExempt" runat="server" Text="Tax Exempt" /></div>
                                <div class="as-value">&nbsp;</div>
                            </div>
                            <asp:Repeater ID="repIVA" runat="server">
                                <ItemTemplate>
                                    <div class="as-field porcentaje">
                                        <div class="as-label">TAX (<asp:Label ID="lblIVAPorc" runat="server" Text='<%# Eval("IVAPorc", "{0:0.##}") %>'></asp:Label>%):</div>
                                        <div class="as-value"><asp:Label ID="lblIVA" runat="server" Text='<%# Eval("IVA", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <div class="as-field importe">
                                <div class="as-label">Total:</div>
                                <div class="as-value"><asp:Label ID="lblTotal" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div id="divHeaderControls" runat="server" class="as-buttons-area">
                            <asp:Button ID="btnEditHeader" runat="server" Text="Editar" OnClick="btnEditHeader_Click" />
                            <asp:Button ID="btnSaveHeader" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSaveHeader_Click" />
                            <asp:Button ID="btnCancelHeader" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelHeader_Click" />
                            <asp:Button ID="btnTerminosCondiciones" runat="server" Text="Términos y condiciones" OnClick="btnTerminosCondiciones_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageHeader" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <div class="as-content-section-title-bar">Conceptos</div>
                <div class="as-data-content">
                    <asp:Panel ID="pnlDetail" runat="server" CssClass="as-data-area" DefaultButton="btnSaveDetail">
                        <div id="divAgregarProducto" runat="server">
                            <asp:Panel ID="pnlBuscarProducto" runat="server" CssClass="as-field buscar-producto icon-button" DefaultButton="btnBuscarProducto">
                                <div class="as-label">Buscar Producto/Servicio:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbProducto" runat="server"></asp:TextBox>
                                    <div class="as-buttons-area">
                                        <asp:Button ID="btnBuscarProducto" runat="server" Text="Buscar" OnClick="btnBuscarProducto_Click" />
                                    </div>
                                    <asp:ImageButton ID="ibtnAgregarProducto" runat="server" ImageUrl="~/resources/images/add-icon.png" ToolTip="Agregar"
                                        OnClick="ibtnAgregarProducto_Click"/>
                                    <uc1:BuscarProducto runat="server" id="BuscarProducto" OnSeleccionado="BuscarProducto_Seleccionado" />
                                </div>
                                <div class="as-input-notes">
                                    Buscar por código o nombre
                                </div>
                            </asp:Panel>
                            <div class="as-field producto-codigo">
                                <div class="as-label">Código:</div>
                                <div class="as-value"><asp:Label ID="lblProductoCodigo" runat="server" Text="-"></asp:Label></div>
                            </div>
                            <div class="as-field descripcion as-required">
                                <div class="as-label">Concepto:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbConcepto" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvConcepto" runat="server" ControlToValidate="txbConcepto" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="El concepto es requerido" CssClass="as-error-message" ValidationGroup="Detail"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field cantidad as-required">
                                <div class="as-label">Cantidad:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbCantidad" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revCantidad" runat="server" ControlToValidate="txbCantidad" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" ValidationGroup="Detalle" CssClass="as-error-message"
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)(\.\d{1,4})?$"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field unidad-medida icon-button">
                                <div class="as-label">UM</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlUnidadMedida" runat="server" DataValueField="ID" DataTextField="Abreviacion"></asp:DropDownList>
                                    <asp:ImageButton ID="ibtnAgregarUnidadMedida" runat="server" ImageUrl="~/resources/images/add-icon.png" ToolTip="Agregar"
                                        OnClick="ibtnAgregarUnidadMedida_Click" />
                                </div>
                            </div>
                            <div class="as-field importe as-required">
                                <div class="as-label">Precio Unitario:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbPrecioUnit" runat="server"></asp:TextBox>
                                    <asp:Label ID="lblMoneda2" runat="server"></asp:Label>
                                    <asp:RequiredFieldValidator ID="rfvPrecioUnit" runat="server" ControlToValidate="txbPrecioUnit" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="El precio unitario es requerido" CssClass="as-error-message" ValidationGroup="Detail"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revPrecioUnit" runat="server" ControlToValidate="txbPrecioUnit" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" ValidationGroup="Detail" CssClass="as-error-message"
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)(\.\d{1,4})?$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div id="divDetalleDescuento" runat="server" class="as-field importe">
                                <div class="as-label">Descuento:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbDescuento" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="rfvDescuento" runat="server" ControlToValidate="txbDescuento" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" ValidationGroup="Detail" CssClass="as-error-message"
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)(\.\d{1,4})?$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field orden-compra">
                                <div class="as-label">Orden de Compra:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbOrdenCompra" runat="server" MaxLength="50"></asp:TextBox>
                                    <div class="as-input-notes">Ingresa número de órden de compra si se requiere especificar por línea</div>
                                </div>
                            </div>
                            <div id="divInventarios" runat="server" visible="false">
                                <div class="as-field">
                                    <div class="as-label">Existencia:</div>
                                    <div class="as-value">
                                        <asp:Label ID="lblProductoExistencia" runat="server"></asp:Label>
                                        <asp:Label ID="lblProductoExistenciaUM" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Almacén:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlConsultaAlmacen" runat="server" DataTextField="Nombre" DataValueField="ID"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlConsultaAlmacen_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="divAgregarNota" runat="server" visible="false">
                            <div class="as-field descripcion as-required">
                                <div class="as-label">Nota:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbConceptoNota" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvConceptoNota" runat="server" ControlToValidate="txbConceptoNota" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="La nota es requerido" CssClass="as-error-message" ValidationGroup="Detail"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnSaveDetail" runat="server" Text="Argegar" CssClass="as-btn-save" ValidationGroup="Detail" OnClick="btnSaveDetail_Click" />
                            <asp:Button ID="btnCancelDetail" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelDetail_Click" />
                            <asp:Button ID="btnAddNota" runat="server" Text="Agregar nota" OnClick="btnAddNota_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageDetail" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:DataList ID="dlstDetail" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstDetail_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column codigo">Código</div>
                                <div class="as-grid-column descripcion">Concepto</div>
                                <div class="as-grid-column cantidad">Cantidad</div>
                                <div class="as-grid-column unidad-medida">UM</div>
                                <div class="as-grid-column importe">Precio Unit</div>
                                <div class="as-grid-column importe">Importe</div>
                                <div class="as-grid-column importe">Descuento</div>
                                <div class="as-grid-column importe">Total</div>
                                <div class="as-grid-column as-buttons-area">&nbsp;</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column codigo">
                                        <div class="as-label">Código:</div>
                                        <div class="as-value"><asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("Codigo") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column descripcion">
                                        <div class="as-label">Concepto:</div>
                                        <div class="as-value"><asp:Label ID="lblConcepto" runat="server" Text='<%# ASWebFramework.Helper.FixTextoSaltoLinea(Eval("Concepto").ToString()) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column cantidad">
                                        <div class="as-label">Cantidad:</div>
                                        <div class="as-value"><asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("Cantidad", "{0:#,##0.####}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column unidad-medida">
                                        <div class="as-label">UM:</div>
                                        <div class="as-value"><asp:Label ID="lblUnidadMedida" runat="server" Text='<%# Eval("UnidadMedida") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Precio Unit:</div>
                                        <div class="as-value"><asp:Label ID="lblPrecioUnitario" runat="server" Text='<%# Eval("PrecioUnitario", "{0:#,##0.00##}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Importe:</div>
                                        <div class="as-value"><asp:Label ID="lblImporte" runat="server" Text='<%# Eval("Importe", "{0:#,##0.00}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Descuento:</div>
                                        <div class="as-value"><asp:Label ID="lblDescuento" runat="server" Text='<%# Eval("Descuento", "{0:#,##0.00}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Total:</div>
                                        <div class="as-value"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.00}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column as-buttons-area">
                                        <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" Visible='<%# !ReadOnly %>' />
                                    </div>
                                </div>
                                <div id="divDatosSat" runat="server" class="as-grid-row datos-sat" visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'>
                                    <div id="divOrdenCompra" runat="server" visible='<%# Eval("TieneOrdenCompra") %>' class="as-grid-column nombre">
                                        <div class="as-title">Orden de Compra:</div>
                                        <asp:Label ID="lblOrdenCompra" runat="server" Text='<%# Eval("OrdenCompra") %>'></asp:Label>
                                    </div>
                                </div>
                                <div id="divDtlInventario" runat="server" class="as-grid-row inventario" visible='<%# Eval("AplicarInventario") %>'>
                                    <div class="as-grid-column estatus">
                                        <asp:Image ID="imgDtlAplicarInventario" runat="server" ImageUrl="~/resources/images/inv-no-procesado.png" 
                                            Visible='<%# !Convert.ToBoolean(Eval("InventarioProcesado")) %>' ToolTip="Inventario Pendiente" />
                                        <asp:Image ID="imgDtlInventarioProcesado" runat="server" ImageUrl="~/resources/images/inv-procesado.png" 
                                            Visible='<%# Eval("InventarioProcesado") %>' ToolTip="Inventario Procesado" />
                                    </div>
                                </div>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
                <div class="as-data-header">
                    <div id="divSellos" runat="server" class="as-data-area datos-timbrado">
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
