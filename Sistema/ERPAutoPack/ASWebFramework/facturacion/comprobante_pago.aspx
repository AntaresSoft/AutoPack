<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="comprobante_pago.aspx.cs" Inherits="ASWebFramework.facturacion.comprobante_pago" %>
<%@ Register Src="~/UserControls/ASUserControls/ASHoraTextBox.ascx" TagPrefix="AntaresSoft" TagName="ASHoraTextBox" %>
<%@ Register Src="~/UserControls/CustomControls/ClavePrivadaCSDControl.ascx" TagPrefix="uc1" TagName="ClavePrivadaCSDControl" %>
<%@ Register Src="~/UserControls/CustomControls/CancelarComprobanteCfdiControl.ascx" TagPrefix="uc1" TagName="CancelarComprobanteCfdiControl" %>
<%@ Register Src="~/UserControls/CustomControls/AgregarComprobanteCfdiRelacionado.ascx" TagPrefix="uc1" TagName="AgregarComprobanteCfdiRelacionado" %>
<%@ Register Src="~/UserControls/CustomControls/AgregarPagoFacturaControl.ascx" TagPrefix="uc1" TagName="AgregarPagoFacturaControl" %>
<%@ Register Src="~/UserControls/CustomControls/SeleccionarClienteControl.ascx" TagPrefix="uc1" TagName="SeleccionarClienteControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/facturas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Comprobante de Pago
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
            <asp:Button ID="btnNotaCredito" runat="server" Text="Crear Nota de Crédito" OnClick="btnNotaCredito_Click" Visible="false" />
            <asp:Button ID="btnEnviar" runat="server" Text="Enviar correo" OnClick="btnEnviar_Click" Visible="false" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-delete" OnClick="btnCancelar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-comprobantes page-comprobante-pago page-header-detail">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <uc1:ClavePrivadaCSDControl runat="server" ID="ClavePrivadaCSDControl" OnClaveCorrecta="ClavePrivadaCSDControl_ClaveCorrecta" />
                <uc1:CancelarComprobanteCfdiControl runat="server" ID="CancelarComprobanteCfdiControl" OnCancelado="CancelarComprobanteCfdiControl_Cancelado" />
                <uc1:AgregarComprobanteCfdiRelacionado runat="server" ID="AgregarComprobanteCfdiRelacionado" OnAgregado="AgregarComprobanteCfdiRelacionado_Agregado" />
                <uc1:AgregarPagoFacturaControl runat="server" id="AgregarPagoFacturaControl" OnActualizado="AgregarPagoFacturaControl_Actualizado" />
                <uc1:SeleccionarClienteControl runat="server" ID="SeleccionarClienteControl" OnClienteSeleccionado="SeleccionarClienteControl_ClienteSeleccionado" 
                    OnNuevoCliente="SeleccionarClienteControl_NuevoCliente" />
                <uc1:ClienteControl runat="server" ID="ClienteControl" OnSaved="ClienteControl_Saved" OnCanceled="ClienteControl_Canceled" />
                <asp:Panel ID="pnlHeader" runat="server" CssClass="as-data-header comprobanteEncabezado" DefaultButton="btnSaveHeader">
                    <div class="as-data-area">
                        <div id="divSustituyeA" runat="server" class="as-field sustituye-a">
                            <div class="as-label">Este comprobante sustituye a:</div>
                            <div class="as-value"><asp:Label ID="lblSustituyeA" runat="server"></asp:Label></div>
                        </div>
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
                                    <asp:Label ID="lblComprobantePagoNumero" runat="server"></asp:Label>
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
                        <div class="as-field lugar-expedicion cp">
                            <div class="as-label">Lugar de expedición:</div>
                            <div class="as-value">
                                <asp:Label ID="lblLugarExpedicion" runat="server"></asp:Label>
                                <asp:TextBox ID="txbLugarExpedicion" runat="server" MaxLength="5"></asp:TextBox>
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
                            <div id="divTotalesDesglozados" runat="server" class="totales-desglozados">
                                <asp:Repeater ID="repTotal" runat="server">
                                    <ItemTemplate>
                                        <div class="as-field importe">
                                            <div class="as-label">Total (<asp:Label ID="lblMonedaClave" runat="server" Text='<%# Eval("MonedaClave") %>'></asp:Label>):</div>
                                            <div class="as-value"><asp:Label ID="lblTotalMoneda" runat="server" Text='<%# Eval("Total", "{0:#,##0.00##}") %>'></asp:Label></div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                            <div class="as-field importe">
                                <div class="as-label">Total Pago MXN:</div>
                                <div class="as-value"><asp:Label ID="lblTotal" runat="server"></asp:Label></div>
                            </div>
                            <div class="impuestos">
                                <div class="impuesto-row titulo">TOTAL IMPUESTOS:</div>
                                <div class="impuesto-row">
                                    <div class="impuesto-col titulo">Impuesto:</div>
                                    <div class="impuesto-col-importe titulo">Base:</div>
                                    <div class="impuesto-col-importe titulo">Importe:</div>
                                </div>
                                <div id="divImpRetISR" runat="server" visible="false" class="impuesto-row">
                                    <div class="impuesto-col">Ret ISR:</div>
                                    <div class="impuesto-col-importe">&nbsp;</div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpRetISRImporte" runat="server"></asp:Label></div>
                                </div>
                                <div id="divImpRetIVA" runat="server" visible="false" class="impuesto-row">
                                    <div class="impuesto-col">Ret IVA:</div>
                                    <div class="impuesto-col-importe">&nbsp;</div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpRetIVAImporte" runat="server"></asp:Label></div>
                                </div>
                                <div id="divImpRetIEPS" runat="server" visible="false" class="impuesto-row">
                                    <div class="impuesto-col">Ret IEPS:</div>
                                    <div class="impuesto-col-importe">&nbsp;</div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpRetIEPSImporte" runat="server"></asp:Label></div>
                                </div>
                                <div id="divImpTrasIVA16" runat="server" visible="false" class="impuesto-row">
                                    <div class="impuesto-col">Tras IVA 16:</div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpTrasIVA16Base" runat="server"></asp:Label></div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpTrasIVA16Importe" runat="server"></asp:Label></div>
                                </div>
                                <div id="divImpTrasIVA8" runat="server" visible="false" class="impuesto-row">
                                    <div class="impuesto-col">Tras IVA 8:</div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpTrasIVA8Base" runat="server"></asp:Label></div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpTrasIVA8Importe" runat="server"></asp:Label></div>
                                </div>
                                <div id="divImpTrasIVA0" runat="server" visible="false" class="impuesto-row">
                                    <div class="impuesto-col">Tras IVA 0:</div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpTrasIVA0Base" runat="server"></asp:Label></div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpTrasIVA0Importe" runat="server"></asp:Label></div>
                                </div>
                                <div id="divImpTrasIVAExento" runat="server" visible="false" class="impuesto-row">
                                    <div class="impuesto-col">Tras IVA Exento:</div>
                                    <div class="impuesto-col-importe"><asp:Label ID="lblImpTrasIVAExentoBase" runat="server"></asp:Label></div>
                                    <div class="impuesto-col-importe">&nbsp;</div>
                                </div>
                            </div>
                        </div>
                        <div id="divHeaderControls" runat="server" class="as-buttons-area">
                            <asp:Button ID="btnEditHeader" runat="server" Text="Editar" OnClick="btnEditHeader_Click" />
                            <asp:Button ID="btnSaveHeader" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSaveHeader_Click" />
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
                                            <asp:Button ID="btnBorrarCompRel" runat="server" Text="Borrar" CssClass="as-btn-delete" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' Visible='<%# !ReadOnly && SustituyeAComprobantePagoID == -1 %>' />
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </asp:Panel>
                <div class="as-content-section-title-bar">Pagos</div>
                <div id="divAgregarConcepto" runat="server">
                    <div class="as-buttons-area">
                        <asp:Button ID="btnAgregarPago" runat="server" Text="Agregar Pago" OnClick="btnAgregarPago_Click" />
                        <asp:Button ID="btnUnirPagos" runat="server" Text="Unir Pagos" OnClick="btnUnirPagos_Click" />
                        <asp:Button ID="btnCancelarUnirPagos" runat="server" Text="Cancelar" CssClass="as-btn-cancel" Visible="false" OnClick="btnCancelarUnirPagos_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageDetail" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
                <div class="as-data-content">
                    <asp:DataList ID="dlstDetail" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstDetail_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column fecha">Fecha de Pago</div>
                                <div class="as-grid-column forma-pago">Forma de Pago</div>
                                <div class="as-grid-column clave">Moneda</div>
                                <div class="as-grid-column tipo-cambio">Tipo Cambio</div>
                                <div class="as-grid-column numero">Referencia</div>
                                <div class="as-grid-column pago-facturas">
                                    <div class="as-grid-column factura-pago">Factura</div>
                                    <div class="as-grid-column parcialidad">Parcialidad</div>
                                    <div class="as-grid-column importe">Importe</div>
                                </div>
                                <div class="as-grid-column as-buttons-area"></div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div id="divSelect" runat="server" visible="false" class="as-grid-column select">
                                        <div class="as-label">&nbsp;</div>
                                        <div class="as-value"><asp:CheckBox ID="chbSeleccionar" runat="server" /></div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha de Pago:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column forma-pago">
                                        <div class="as-label">Forma de Pago:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblFormaPago" runat="server" Text='<%# Eval("FormaPagoDesc") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column clave">
                                        <div class="as-label">Moneda:</div>
                                        <div class="as-value">
                                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("MonedaClave") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column tipo-cambio">
                                        <div class="as-label">Tipo Cambio:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblTipoCambio" runat="server" Text='<%# Eval("TipoCambio", "{0:#,##0.00####}") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column numero">
                                        <div class="as-label">Referencia:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblReferencia" runat="server" Text='<%# Eval("Referencia") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column pago-facturas">
                                        <asp:Repeater ID="repFacturas" runat="server" DataSource='<%# Eval("Facturas") %>'>
                                            <ItemTemplate>
                                                <div>
                                                    <div class="as-grid-column factura-pago">
                                                        <div class="as-label">Factura:</div>
                                                        <div class="as-value">
                                                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("Factura.SerieNumero") %>'></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="as-grid-column parcialidad">
                                                        <div class="as-label">Parcialidad:</div>
                                                        <div class="as-value">
                                                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("Parcialidad") %>'></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="as-grid-column importe">
                                                        <div class="as-label">Importe:</div>
                                                        <div class="as-value">
                                                            <asp:Label ID="Label3" runat="server" Text='<%# Eval("Importe", "{0:#,##0.00}") %>'></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                        <div>
                                            <div class="as-grid-column factura-pago">&nbsp;</div>
                                            <div class="as-grid-column parcialidad">&nbsp;</div>
                                            <div class="as-grid-column importe total">
                                                <div class="as-label">Total:</div>
                                                <div class="as-value">
                                                    <asp:Label ID="lblTotalPago" runat="server" Text='<%# Eval("Total", "{0:#,##0.00}") %>'></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="as-grid-column as-buttons-area">
                                        <asp:Button ID="btnBorrar" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" Visible='<%# !ReadOnly %>' />
                                    </div>
                                </div>
                                <div id="divDatosOrdBen" runat="server" visible='<%# Eval("FormaPagoBancarizado") %>'>
                                    <div class="as-grid-row">
                                        <div class="as-grid-column datos-ordben">
                                            <span class="as-title">Cuenta Ordenante:</span>
                                            <asp:Label ID="lblCuentaOrdenante" runat="server" Text='<%# Eval("CuentaOrdenante") %>'></asp:Label>
                                        </div>
                                        <div runat="server" class="as-grid-column datos-ordben" visible='<%# Eval("FormaPago").ToString() != "05" && Eval("FormaPago").ToString() != "06" %>'>
                                            <span class="as-title">Banco Ordenante:</span>
                                            <asp:Label ID="lblBancoOrdenante" runat="server" Text='<%# Eval("BancoOrdenante") %>'></asp:Label>
                                        </div>
                                        <div class="as-grid-column datos-ordben">
                                            <span class="as-title">RFC Entidad Emisora:</span>
                                            <asp:Label ID="lblRFCCuentaOrdenante" runat="server" Text='<%# Eval("RFCCuentaOrdenante") %>'></asp:Label>
                                        </div>
                                        <div></div>
                                    </div>
                                    <div runat="server" class="as-grid-row" visible='<%# Eval("FormaPago").ToString() != "06" %>' >
                                        <div class="as-grid-column datos-ordben">
                                            <span class="as-title">Cuenta Beneficiario:</span>
                                            <asp:Label ID="lblCuentaBeneficiarios" runat="server" Text='<%# Eval("CuentaBeneficiario") %>'></asp:Label>
                                        </div>
                                        <div class="as-grid-column datos-ordben">
                                            <span class="as-title">RFC Entidad Destino:</span>
                                            <asp:Label ID="lblRFCCuentaBeneficiario" runat="server" Text='<%# Eval("RFCCuentaBeneficiario") %>'></asp:Label>
                                        </div>
                                        <div></div>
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
