<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="cotizacion.aspx.cs" Inherits="ASWebFramework.cotizaciones.cotizacion" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProducto.ascx" TagPrefix="uc1" TagName="BuscarProducto" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProductoControl.ascx" TagPrefix="uc1" TagName="ProductoControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/TerminosCondicionesControl.ascx" TagPrefix="uc1" TagName="TerminosCondicionesControl" %>
<%@ Register Src="~/UserControls/CustomControls/PanelComentariosControl.ascx" TagPrefix="uc1" TagName="PanelComentariosControl" %>
<%@ Register Src="~/UserControls/CustomControls/AdjuntarArchivosControl.ascx" TagPrefix="uc1" TagName="AdjuntarArchivosControl" %>
<%@ Register Src="~/UserControls/CustomControls/SeleccionarClienteControl.ascx" TagPrefix="uc1" TagName="SeleccionarClienteControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/UnidadMedidaControl.ascx" TagPrefix="AntaresSoft" TagName="UnidadMedidaControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarClienteContacto.ascx" TagPrefix="AntaresSoft" TagName="BuscarClienteContacto" %>
<%@ Register Src="~/UserControls/ObjectDataControls/CotizacionControl.ascx" TagPrefix="AntaresSoft" TagName="CotizacionControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ContactoControl.ascx" TagPrefix="AntaresSoft" TagName="ContactoControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/cotizaciones.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Cotización  - <span class="titulo-numero-folios">#<asp:Label ID="lblTituloCotizacionNumero" runat="server"></asp:Label></span>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir" />
        </Triggers>
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnEditar" runat="server" Text="Editar" OnClick="btnEditar_Click" />
            <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" OnClick="btnImprimir_Click" />
            <asp:Button ID="btnCopiar" runat="server" Text="Copiar" OnClick="btnCopiar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-delete" OnClick="btnCancelar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-header-detail page-cotizacion">
        <asp:UpdatePanel ID="upContent" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnAdjuntar" />
            </Triggers>
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />  
                <uc1:ProductoControl runat="server" ID="ProductoControl" OnSaved="ProductoControl_Saved" />
                <uc1:TerminosCondicionesControl runat="server" id="TerminosCondicionesControl" TipoTerminoCondicion="Cotizacion" />
                <uc1:AdjuntarArchivosControl runat="server" ID="AdjuntarArchivosControl"
                    OnArchivoAdjuntado="AdjuntarArchivosControl_ArchivoAdjuntado" OnMessageReturned="AdjuntarArchivosControl_MessageReturned" />
                <uc1:SeleccionarClienteControl runat="server" ID="SeleccionarClienteControl" OnClienteSeleccionado="SeleccionarClienteControl_ClienteSeleccionado" 
                    OnNuevoCliente="SeleccionarClienteControl_NuevoCliente" />
                <AntaresSoft:ContactoControl runat="server" ID="ContactoControl" OnSaved="ContactoControl_Saved" />
                <uc1:ClienteControl runat="server" ID="ClienteControl" OnSaved="ClienteControl_Saved" OnCanceled="ClienteControl_Canceled" />
                <AntaresSoft:UnidadMedidaControl runat="server" ID="UnidadMedidaControl" OnUpdated="UnidadMedidaControl_Updated" />
                <AntaresSoft:CotizacionControl runat="server" ID="CotizacionControl" OnCreated="CotizacionControl_Created" />
                <asp:Panel ID="pnlHeader" runat="server" CssClass="as-data-header" DefaultButton="btnSaveHeader">
                    <div class="as-data-area">
                        <div class="fechas">
                            <div class="as-field fecha">
                                <div class="as-label">Fecha creado:</div>
                                <div class="as-value"><asp:Label ID="lblFecha" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="as-field estatus">
                            <div class="as-label">Estatus:</div>
                            <div class="as-value">
                                <asp:Label ID="lblEstatus" runat="server"></asp:Label>
                                <asp:Image ID="imgAprobado" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" ToolTip="Aprobada" />
                            </div>
                        </div>
                        <div class="as-field nombre-empresa">
                            <div class="as-label">Cliente:</div>
                            <div class="as-value">
                                <asp:HiddenField ID="hfldClienteCorreo" runat="server" />
                                <asp:Label ID="lblClienteNumero" runat="server"></asp:Label> -
                                <asp:Label ID="lblClienteNombre" runat="server"></asp:Label>
                            </div>
                            <div id="divCambiarCliente" runat="server" class="as-buttons-area">
                                <asp:LinkButton ID="lbtnCambiarCliente" runat="server" Text="Cambiar cliente" CssClass="link"
                                    OnClick="lbtnCambiarCliente_Click"></asp:LinkButton>
                            </div>
                        </div>
                        <div class="as-field">
                        </div>
                        <div class="as-field contacto">
                            <div class="as-label">Contacto:</div>
                            <div class="as-value">
                                <asp:Label ID="lblContacto" runat="server"></asp:Label>
                                <AntaresSoft:BuscarClienteContacto runat="server" ID="BuscarClienteContacto" OnAgregarNuevo="BuscarClienteContacto_AgregarNuevo" />
                            </div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="as-header-row">
                            <div class="as-field tiempo-entrega">
                                <div class="as-label">Tiempo de entrega:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblTiempoEntrega" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbTiempoEntrega" runat="server" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                            <div class="as-field terminos-pago">
                                <div class="as-label">Términos de pago:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblTerminosPago" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbTerminosPago" runat="server" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                            <div class="as-field referencia">
                                <div class="as-label">Referencia / O.C.:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblReferencia" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbReferencia" runat="server" MaxLength="100"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="as-header-row">
                            <div class="as-field nombre">
                                <div class="as-label">Creado por:</div>
                                <div class="as-value"><asp:Label ID="lblCreadoPor" runat="server"></asp:Label></div>
                            </div>
                            <div id="divCanceladoPor" runat="server" class="as-field">
                                <div class="as-field nombre">
                                    <div class="as-label">Cancelado por:</div>
                                    <div class="as-value"><asp:Label ID="lblCanceladoPor" runat="server"></asp:Label></div>
                                </div>
                                <div class="as-field nombre">
                                    <div class="as-label">Fecha cancelado:</div>
                                    <div class="as-value"><asp:Label ID="lblFechaCancelado" runat="server"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="as-field nota">
                            <div class="as-label">Nota:</div>
                            <div class="as-value">
                                <asp:Label ID="lblNota" runat="server"></asp:Label>
                                <asp:TextBox ID="txbNota" runat="server" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="totales">
                            <div class="as-field moneda">
                                <div class="as-label">Moneda:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblMoneda" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave" AutoPostBack="true" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div id="divTipoCambio" runat="server" class="as-field tipo-cambio">
                                <asp:HiddenField ID="hfldTipoCambio" runat="server" />
                                <div class="as-label">Tipo Cambio:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblTipoCambio" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbTipoCambio" runat="server" Text="1" Enabled="false"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" ValidationGroup="Header" CssClass="as-error-message"
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-data-spacer"></div>
                            <div class="as-field importe">
                                <div class="as-label">Subtotal:</div>
                                <div class="as-value"><asp:Label ID="lblSubtotal" runat="server"></asp:Label></div>
                            </div>
                            <div id="divDescuento" runat="server" class="as-field porcentaje">
                                <asp:HiddenField ID="hfldModificarDescuento" runat="server" />
                                <div id="divDescuentoLectura" runat="server">
                                    <div class="as-label">Descuento<asp:Label ID="lblDescuentoPorc" runat="server"></asp:Label>:</div>
                                    <div class="as-value"><asp:Label ID="lblDescuento" runat="server"></asp:Label></div>
                                </div>
                                <div id="divDescuentoEscritura" runat="server" class="porcentaje">
                                    <div class="as-label">Porcentaje Descuento:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbDescuentoPorc" runat="server"></asp:TextBox> %
                                        <asp:RegularExpressionValidator ID="revDescuentoPorc" runat="server" 
                                            ControlToValidate="txbDescuentoPorc" CssClass="as-error-message" Display="Dynamic" 
                                            ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Header"
                                            SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                            <div id="divImpuesto" runat="server">
                                <div id="divImpuestoPorcLectura" runat="server">
                                    <div class="as-field porcentaje">
                                        <div class="as-label"><asp:Label ID="lblImpuestoLecturaLabel" runat="server" Text="IVA"></asp:Label> <asp:Label ID="lblImpuestoPorc" runat="server"></asp:Label>%:</div>
                                        <div class="as-value"><asp:Label ID="lblImpuesto" runat="server"></asp:Label></div>
                                    </div>
                                    <div id="divRetISRLectura" runat="server" class="as-field porcentaje">
                                        <div class="as-label">Ret ISR <asp:Label ID="lblRetISRPorc" runat="server"></asp:Label>%:</div>
                                        <div class="as-value"><asp:Label ID="lblRetISR" runat="server"></asp:Label></div>
                                    </div>
                                </div>
                                <div id="divImpuestoPorcEscritura" runat="server">
                                    <div class="as-field porcentaje">
                                        <div class="as-label">Porcentaje <asp:Label ID="lblImpuestoEscrituraLabel" runat="server" Text="IVA"></asp:Label>:</div>
                                        <div class="as-value">
                                            <asp:TextBox ID="txbImpuesto" runat="server"></asp:TextBox> %
                                            <asp:RegularExpressionValidator ID="revImpuesto" runat="server" 
                                                ControlToValidate="txbImpuesto" CssClass="as-error-message" Display="Dynamic" 
                                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Header"
                                                SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div id="divRetISREscritura" runat="server" class="as-field porcentaje">
                                        <div class="as-label">Porcentaje Ret ISR:</div>
                                        <div class="as-value">
                                            <asp:TextBox ID="txbRetISRPorc" runat="server"></asp:TextBox> %
                                            <asp:RegularExpressionValidator ID="revRetISRPorc" runat="server" 
                                                ControlToValidate="txbRetISRPorc" CssClass="as-error-message" Display="Dynamic" 
                                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Header"
                                                SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="as-field importe">
                                <div class="as-label">Total:</div>
                                <div class="as-value"><asp:Label ID="lblTotal" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div id="divHeaderControls" runat="server" class="as-buttons-area">
                            <asp:Button ID="btnEditHeader" runat="server" Text="Editar" OnClick="btnEditHeader_Click" />
                            <asp:Button ID="btnSaveHeader" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Header" OnClick="btnSaveHeader_Click" />
                            <asp:Button ID="btnCancelHeader" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelHeader_Click" />
                            <asp:Button ID="btnTerminosCondiciones" runat="server" Text="Términos y condiciones" OnClick="btnTerminosCondiciones_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageHeader" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <div class="as-container-panel">
                    <div class="as-container-panel">
                        <div class="as-content-section-title-bar">Conceptos</div>
                        <div class="as-data-content">
                            <asp:Panel ID="pnlDetail" runat="server" CssClass="as-data-area" DefaultButton="btnSaveDetail">
                                <div class="as-field">
                                    <div class="as-label">Agregar:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlTipoConcepto" runat="server" RepeatDirection="Horizontal"
                                            AutoPostBack="true" OnSelectedIndexChanged="rbtnlTipoConcepto_SelectedIndexChanged">
                                            <asp:ListItem Text="Producto/Servicio" Value="Producto" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Nota" Value="Nota"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div id="divAgregarProducto" runat="server">
                                    <asp:Panel ID="pnlBuscarProducto" runat="server" CssClass="as-field buscar-producto icon-button" DefaultButton="btnBuscarProducto">
                                        <div class="as-label">Buscar Producto:</div>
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
                                            <asp:RadioButtonList ID="rbtnlTipoDescuento" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Text="Porcentaje" Value="P" Selected="True" />
                                                <asp:ListItem Text="Importe" Value="I" />
                                            </asp:RadioButtonList>
                                            <asp:RegularExpressionValidator ID="rfvDescuento" runat="server" ControlToValidate="txbDescuento" Display="Dynamic" SetFocusOnError="True"
                                                ErrorMessage="Valor inválido" ValidationGroup="Detail" CssClass="as-error-message"
                                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)(\.\d{1,4})?$" ></asp:RegularExpressionValidator>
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
                                        <div class="as-grid-column importe">Subtotal</div>
                                        <div class="as-grid-column importe">Descuento</div>
                                        <div class="as-grid-column importe">Total</div>
                                        <div class="as-grid-column as-buttons-area">&nbsp;</div>
                                        <div class="as-grid-column sort">&nbsp;</div>
                                    </div>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                        <div class="as-grid-row">
                                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                            <div class="as-grid-column codigo">
                                                <div class="as-label">Código:</div>
                                                <div class="as-value"><asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("Producto.Codigo") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column descripcion">
                                                <div class="as-label">Concepto:</div>
                                                <div class="as-value"><asp:Label ID="lblConcepto" runat="server" Text='<%# Eval("Concepto") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column cantidad">
                                                <div class="as-label">Cantidad:</div>
                                                <div class="as-value"><asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("Cantidad", "{0:#,##0.####}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column unidad-medida">
                                                <div class="as-label">UM:</div>
                                                <div class="as-value"><asp:Label ID="lblUM" runat="server" Text='<%# Eval("UnidadMedida") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column importe">
                                                <div class="as-label">Precio Unit:</div>
                                                <div class="as-value"><asp:Label ID="lblPrecioUnitario" runat="server" Text='<%# Eval("PrecioUnitario", "{0:#,##0.####}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column importe">
                                                <div class="as-label">Subtotal:</div>
                                                <div class="as-value"><asp:Label ID="lblSubtotal" runat="server" Text='<%# Eval("Importe", "{0:#,##0.####}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column importe">
                                                <div class="as-label">Descuento:</div>
                                                <div class="as-value"><asp:Label ID="lblDescuento" runat="server" Text='<%# Eval("Descuento", "{0:#,##0.####}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column importe">
                                                <div class="as-label">Total:</div>
                                                <div class="as-value"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.####}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column as-buttons-area">
                                                <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" Visible='<%# !ReadOnly %>' />
                                            </div>
                                            <div class="as-grid-column sort">
                                                <asp:ImageButton ID="ibtnSubir" runat="server" ImageUrl="~/resources/images/move_up.png" AlternateText="Subir" CommandName="Subir" Visible='<%# !ReadOnly %>' />
                                                <asp:ImageButton ID="ibtnBajar" runat="server" ImageUrl="~/resources/images/move_down.png" AlternateText="Bajar" CommandName="Bajar" Visible='<%# !ReadOnly %>' />
                                            </div>
                                        </div>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>
                        </div>
                    </div>
                    <div class="as-container-panel panel-comentarios">
                        <uc1:PanelComentariosControl runat="server" ID="PanelComentariosControl" />
                    </div>
                </div>
                <div id="divArchivos" runat="server" class="as-data-area archivos">
                    <div class="as-content-section-title-bar">Archivos</div>
                    <div class="as-field add">
                        <div class="as-buttons-area">
                            <asp:Button ID="btnAdjuntar" runat="server" Text="Adjuntar archivo" OnClick="btnAdjuntar_Click" />
                        </div>
                    </div>
                    <div class="as-data-content">
                        <asp:DataList ID="dlstArchivos" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstArchivos_ItemCommand" OnItemCreated="dlstArchivos_ItemCreated">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column fecha">Fecha adjuntado</div>
                                    <div class="as-grid-column nombre">Archivo</div>
                                    <div class="as-grid-column estatus">Tipo</div>
                                    <div class="as-grid-column estatus">Imprimir</div>
                                    <div class="as-grid-column as-buttons-area"></div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                    <div class="as-grid-row">
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                        <div class="as-grid-column fecha">
                                            <div class="as-label">Fecha:</div>
                                            <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Convert.ToDateTime(Eval("Fecha"))) %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column nombre">
                                            <div class="as-label">Archivo:</div>
                                            <div class="as-value"><asp:Label ID="lblArchivo" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label">Tipo:</div>
                                            <div class="as-value"><asp:Label ID="lblTipo" runat="server" Text='<%# Eval("Tipo") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label">Imprimir:</div>
                                            <div class="as-value">
                                                <asp:CheckBox ID="chbImprimir" runat="server" Visible='<%# Eval("Imagen") %>'
                                                    AutoPostBack="true" OnCheckedChanged="chbImprimir_CheckedChanged" />
                                            </div>
                                        </div>
                                        <div class="as-grid-column as-buttons-area">
                                            <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" Visible='<%# !ReadOnly %>' />
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
