<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="nota_credito.aspx.cs" Inherits="ASWebFramework.facturacion.nota_credito" %>
<%@ Register Src="~/UserControls/ASUserControls/ASHoraTextBox.ascx" TagPrefix="AntaresSoft" TagName="ASHoraTextBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProducto.ascx" TagPrefix="uc1" TagName="BuscarProducto" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProductoControl.ascx" TagPrefix="uc1" TagName="ProductoControl" %>
<%@ Register Src="~/UserControls/CustomControls/ClavePrivadaCSDControl.ascx" TagPrefix="uc1" TagName="ClavePrivadaCSDControl" %>
<%@ Register Src="~/UserControls/CustomControls/CancelarComprobanteCfdiControl.ascx" TagPrefix="uc1" TagName="CancelarComprobanteCfdiControl" %>
<%@ Register Src="~/UserControls/CustomControls/AgregarComprobanteCfdiRelacionado.ascx" TagPrefix="uc1" TagName="AgregarComprobanteCfdiRelacionado" %>
<%@ Register Src="~/UserControls/CustomControls/SeleccionarClienteControl.ascx" TagPrefix="uc1" TagName="SeleccionarClienteControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/facturas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Nota de Crédito
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir" />
            <asp:PostBackTrigger ControlID="btnXML" />
            <asp:PostBackTrigger ControlID="btnXmlPreview" />
            <asp:PostBackTrigger ControlID="btnAcuseCancelacion" />
        </Triggers>
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnEditar" runat="server" Text="Editar" OnClick="btnEditar_Click" />
            <asp:Button ID="btnSellar" runat="server" Text="Sellar" CssClass="as-btn-save" OnClick="btnSellar_Click" />
            <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" OnClick="btnImprimir_Click" />
            <asp:Button ID="btnXml" runat="server" Text="Descargar XML" OnClick="btnXml_Click" />
            <asp:Button ID="btnXmlPreview" runat="server" Text="Preview XML" OnClick="btnXmlPreview_Click" />
            <asp:Button ID="btnAcuseCancelacion" runat="server" Text="Acuse Cancelación" OnClick="btnAcuseCancelacion_Click" />
            <asp:Button ID="btnEnviar" runat="server" Text="Enviar correo" OnClick="btnEnviar_Click" Visible="false" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-delete" OnClick="btnCancelar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-comprobantes page-factura page-header-detail">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <uc1:ClavePrivadaCSDControl runat="server" ID="ClavePrivadaCSDControl" OnClaveCorrecta="ClavePrivadaCSDControl_ClaveCorrecta" />
                <uc1:CancelarComprobanteCfdiControl runat="server" ID="CancelarComprobanteCfdiControl" OnCancelado="CancelarComprobanteCfdiControl_Cancelado" />
                <uc1:AgregarComprobanteCfdiRelacionado runat="server" ID="AgregarComprobanteCfdiRelacionado" OnAgregado="AgregarComprobanteCfdiRelacionado_Agregado" />
                <uc1:ProductoControl runat="server" ID="ProductoControl" OnSaved="ProductoControl_Saved" />
                <uc1:SeleccionarClienteControl runat="server" ID="SeleccionarClienteControl" OnClienteSeleccionado="SeleccionarClienteControl_ClienteSeleccionado" 
                    OnNuevoCliente="SeleccionarClienteControl_NuevoCliente" />
                <uc1:ClienteControl runat="server" ID="ClienteControl" OnSaved="ClienteControl_Saved" OnCanceled="ClienteControl_Canceled" />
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
                                    <asp:Label ID="lblNotaCreditoNumero" runat="server"></asp:Label>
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
                            <div class="as-field metodo-pago">
                                <div class="as-label">Método de pago:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblMetodoPago" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlMetodoPago" runat="server" DataTextField="Descripcion" DataValueField="Clave" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="as-field forma-pago">
                                <div class="as-label">Forma de pago:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblFormaPago" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlFormaPago" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="as-field condiciones-pago">
                                <div class="as-label">Condiciones de pago:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblCondicionesPago" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbCondicionesPago" runat="server" MaxLength="1000"></asp:TextBox>
                                </div>
                            </div>
                            <div class="as-field lugar-expedicion cp">
                                <div class="as-label">Lugar de expedición:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblLugarExpedicion" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbLugarExpedicion" runat="server" MaxLength="5"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div>
                            <div class="as-field metodo-pago">
                                <div class="as-label">Exportación:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblExportacion" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlExportacion" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="as-field usocfdi">
                                <div class="as-label">Uso del CFDI:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblUsoCFDI" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlUsoCfdi" runat="server" DataTextField="Descripcion" DataValueField="Clave" Enabled="false"></asp:DropDownList>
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
                            <div class="as-value"><asp:Label ID="lblEstatus" runat="server"></asp:Label></div>
                        </div>
                        <div id="divDatosCancelacion" runat="server" class="datos-cancelacion">
                            <div class="as-field fecha">
                                <div class="as-label">Fecha cancelación:</div>
                                <div class="as-value"><asp:Label ID="lblFechaCancelacion" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field nota">
                                <div class="as-label">Motivo cancelación:</div>
                                <div class="as-value"><asp:Label ID="lblMotivoCancelacion" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="datos-usuarios">
                            <div id="divTimbradaPor" runat="server" class="as-field">
                                <div class="as-label">Timbrada por:</div>
                                <div class="as-value"><asp:Label ID="lblUsuarioTimbra" runat="server"></asp:Label></div>
                            </div>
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
                            <div runat="server" id="divIEPS" class="as-field importe">
                                <div class="as-label">IEPS:</div>
                                <div class="as-value"><asp:Label ID="lblIEPS" runat="server"></asp:Label></div>
                            </div>
                            <asp:Repeater ID="repIVA" runat="server">
                                <ItemTemplate>
                                    <div class="as-field porcentaje">
                                        <div class="as-label">IVA (<asp:Label ID="lblIVAPorc" runat="server" Text='<%# Eval("IVAPorc", "{0:0.##}") %>'></asp:Label>%):</div>
                                        <div class="as-value"><asp:Label ID="lblIVA" runat="server" Text='<%# Eval("IVA", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <div runat="server" id="divRetISR" class="as-field importe">
                                <div class="as-label">Ret. I.S.R.:</div>
                                <div class="as-value"><asp:Label ID="lblRetISR" runat="server"></asp:Label></div>
                            </div>
                            <div runat="server" id="divRetIVA" class="as-field importe">
                                <div class="as-label">Ret. I.V.A.:</div>
                                <div class="as-value"><asp:Label ID="lblRetIVA" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field importe">
                                <div class="as-label">Total:</div>
                                <div class="as-value"><asp:Label ID="lblTotal" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div id="divHeaderControls" runat="server" class="as-buttons-area">
                            <asp:Button ID="btnEditHeader" runat="server" Text="Editar" OnClick="btnEditHeader_Click" />
                            <asp:Button ID="btnSaveHeader" runat="server" Text="Guardar" ValidationGroup="Encabezado" CssClass="as-btn-save" OnClick="btnSaveHeader_Click" />
                            <asp:Button ID="btnCancelHeader" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelHeader_Click" />
                            <asp:Button ID="btnAgregarComprobanteRelacionado" runat="server" Text="Agregar comprobante relacionado" OnClick="btnAgregarComprobanteRelacionado_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageHeader" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div id="divComprobantesRelacionados" runat="server" class="as-data-area comprobantes-relacionados">
                        <div class="as-field">
                            <div class="as-label">Comprobantes Relacionados:</div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Tipo de Relación:</div>
                            <div class="as-value">
                                <asp:Label ID="lblTipoRelacion" runat="server"></asp:Label>
                                <asp:DropDownList ID="ddlTipoRelacion" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvTipoRelacion" runat="server" ControlToValidate="ddlTipoRelacion" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="El tipo de relación es requerido" CssClass="as-error-message" ValidationGroup="Encabezado"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <asp:Repeater ID="repComprobantesRelacionados" runat="server" 
                            OnItemCommand="repComprobantesRelacionados_ItemCommand">
                            <ItemTemplate>
                                <div class="as-field">
                                    <div class="as-label">UUID:</div>
                                    <div class="as-value">
                                        <asp:LinkButton ID="lbtnCompRelUUID" runat="server" Text='<%# Eval("UUID") %>' CommandArgument='<%# Eval("RelacionadoID") %>' CommandName="Open" CssClass="link" Enabled='<%# Eval("RelacionadoID").ToString() != "-1" %>'></asp:LinkButton>
                                        <div class="as-buttons-area">
                                            <asp:Button ID="btnBorrarCompRel" runat="server" Text="Borrar" CssClass="as-btn-delete" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' Visible='<%# !ReadOnly %>' />
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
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
                                    Buscar por código, nombre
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
                            <div class="as-field unidad-medida">
                                <div class="as-label">UM</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlUnidadMedida" runat="server" DataValueField="ID" DataTextField="Abreviacion"></asp:DropDownList>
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
                                <div class="as-value"><asp:TextBox ID="txbOrdenCompra" runat="server" MaxLength="50"></asp:TextBox></div>
                            </div>
                            <div id="divDatosSAT" runat="server" class="datos-sat">
                                <div class="as-field">
                                    <div class="as-label">Código SAT:</div>
                                    <div class="as-value"><asp:Label ID="lblClaveProdServ" runat="server" Text="84111506"></asp:Label></div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Unidad Medida SAT:</div>
                                    <div class="as-value"><asp:Label ID="lblClaveUnidad" runat="server" Text="ACT"></asp:Label></div>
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
                                    <div class="as-grid-column nombre">
                                        <div class="as-title">IVA (<asp:Label ID="lblIVAPorc" runat="server" Text='<%# Eval("IVAPorc", "{0:P0}") %>'></asp:Label>):</div>
                                        <asp:Label ID="lblIVA" runat="server" Text='<%# Convert.ToBoolean(Eval("IVAGravado")) ? "Gravado" : Convert.ToBoolean(Eval("IVAExento")) ? "Exento" : Eval("IVA", "{0:#,##0.00}") %>'></asp:Label>
                                    </div>
                                    <div id="divIEPS" runat="server" visible='<%# Eval("IEPSAplicar") %>' class="as-grid-column nombre">
                                        <div class="as-title">IEPS:</div>
                                        <asp:Label ID="lblIEPS" runat="server" Text='<%# Convert.ToBoolean(Eval("IEPSExento")) ? "Exento" : Eval("IEPS", "{0:#,##0.00}") %>'></asp:Label>
                                    </div>
                                    <div class="as-grid-column nombre">
                                        <div class="as-title">Código SAT:</div>
                                        <asp:Label ID="lblClaveProdServ" runat="server" Text='<%# Eval("ClaveProdServ") %>'></asp:Label>
                                    </div>
                                    <div class="as-grid-column nombre">
                                        <div class="as-title">Unidad Medida SAT:</div>
                                        <asp:Label ID="lblClaveUnidad" runat="server" Text='<%# Eval("ClaveUnidad") %>'></asp:Label>
                                    </div>
                                    <div id="divOrdenCompra" runat="server" visible='<%# Eval("TieneOrdenCompra") %>' class="as-grid-column nombre">
                                        <div class="as-title">Orden de Compra:</div>
                                        <asp:Label ID="lblOrdenCompra" runat="server" Text='<%# Eval("OrdenCompra") %>'></asp:Label>
                                    </div>
                                </div>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
                <div class="as-data-header">
                    <div id="divSellos" runat="server" class="as-data-area datos-timbrado">
                        <div id="divQR" runat="server" class="codigobarras">
                            <asp:Image ID="imgQRCode" runat="server" />
                        </div>
                        <div class="as-field">
                            <div class="as-label">Certificado SAT:</div>
                            <div class="as-value"><asp:Label ID="lblCertificadoSAT" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Folio fiscal (UUID):</div>
                            <div class="as-value">
                                <asp:Label ID="lblUUID" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Fecha de certificación:</div>
                            <div class="as-value"><asp:Label ID="lblFechaCertificacion" runat="server"></asp:Label></div>
                        </div>
                        <div id="divAcuseCancelacion" runat="server">
                            <div class="as-data-spacer"></div>
                            <div class="as-field">
                                <div class="as-label">Fecha de Cancelación:</div>
                                <div class="as-value"><asp:Label ID="lblAcuseCancelacionFechaCancelacion" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Motivo Cancelación:</div>
                                <div class="as-value"><asp:Label ID="lblAcuseCancelacionMotivoCancelacion" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Folio Relacionado:</div>
                                <div class="as-value"><asp:Label ID="lblAcuseCancelacionFolioRelacion" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="as-field sello-digital">
                            <div class="as-label">Cadena original del complemento de certificación digital del SAT:</div>
                            <div class="as-value"><asp:Label ID="lblCadenaOriginalTimbre" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field sello-digital">
                            <div class="as-label">Sello digital emisor:</div>
                            <div class="as-value"><asp:Label ID="lblSelloDigitalCFD" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field sello-digital">
                            <div class="as-label">Sello digital SAT:</div>
                            <div class="as-value"><asp:Label ID="lblSelloDigitalSAT" runat="server"></asp:Label></div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
