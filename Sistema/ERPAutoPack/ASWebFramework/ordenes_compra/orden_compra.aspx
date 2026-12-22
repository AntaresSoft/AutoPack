<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="orden_compra.aspx.cs" Inherits="ASWebFramework.ordenes_compra.orden_compra" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProducto.ascx" TagPrefix="uc1" TagName="BuscarProducto" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProductoControl.ascx" TagPrefix="uc1" TagName="ProductoControl" %>
<%@ Register Src="~/UserControls/CustomControls/PanelComentariosControl.ascx" TagPrefix="uc1" TagName="PanelComentariosControl" %>
<%@ Register Src="~/UserControls/CustomControls/AdjuntarArchivosControl.ascx" TagPrefix="uc1" TagName="AdjuntarArchivosControl" %>
<%@ Register Src="~/UserControls/CustomControls/SeleccionarProveedorControl.ascx" TagPrefix="uc1" TagName="SeleccionarProveedorControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProveedorControl.ascx" TagPrefix="uc1" TagName="ProveedorControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/UnidadMedidaControl.ascx" TagPrefix="AntaresSoft" TagName="UnidadMedidaControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProveedorContacto.ascx" TagPrefix="AntaresSoft" TagName="BuscarProveedorContacto" %>
<%@ Register Src="~/UserControls/ObjectDataControls/DireccionControl.ascx" TagPrefix="AntaresSoft" TagName="DireccionControl" %>
<%@ Register Src="~/UserControls/CustomControls/RecibirOrdenCompraConFacturaControl.ascx" TagPrefix="AntaresSoft" TagName="RecibirOrdenCompraConFacturaControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarClienteInline.ascx" TagPrefix="uc1" TagName="BuscarClienteInline" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/compras.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Orden de Compra  - <span class="titulo-numero-folios">#<asp:Label ID="lblTituloOrdenCompraNumero" runat="server"></asp:Label></span>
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
            <div class="separator"></div>
            <asp:Button ID="btnRecibir" runat="server" Text="Recibir con factura" CssClass="as-btn-save" OnClick="btnRecibir_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-delete" OnClick="btnCancelar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-header-detail page-orden-compra">
        <asp:UpdatePanel ID="upContent" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnAdjuntar" />
            </Triggers>
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />  
                <uc1:ProductoControl runat="server" ID="ProductoControl" OnSaved="ProductoControl_Saved" />
                <uc1:AdjuntarArchivosControl runat="server" ID="AdjuntarArchivosControl"
                    OnArchivoAdjuntado="AdjuntarArchivosControl_ArchivoAdjuntado" OnMessageReturned="AdjuntarArchivosControl_MessageReturned" />
                <uc1:SeleccionarProveedorControl runat="server" ID="SeleccionarProveedorControl" OnProveedorSeleccionado="SeleccionarProveedorControl_ProveedorSeleccionado" 
                    OnNuevoProveedor="SeleccionarProveedorControl_NuevoProveedor" />
                <uc1:ProveedorControl runat="server" ID="ProveedorControl" OnSaved="ProveedorControl_Saved" OnCanceled="ProveedorControl_Canceled" />
                <AntaresSoft:UnidadMedidaControl runat="server" ID="UnidadMedidaControl" OnUpdated="UnidadMedidaControl_Updated" />
                <AntaresSoft:DireccionControl runat="server" ID="DireccionControl" OnSaved="DireccionControl_Saved" />
                <AntaresSoft:RecibirOrdenCompraConFacturaControl runat="server" ID="RecibirOrdenCompraConFacturaControl"
                    OnRecibido="RecibirOrdenCompraConFacturaControl_Recibido" OnError="RecibirOrdenCompraConFacturaControl_Error" />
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
                            <div class="as-label">Proveedor:</div>
                            <div class="as-value">
                                <asp:HiddenField ID="hfldProveedorCorreo" runat="server" />
                                <asp:Label ID="lblProveedorNumero" runat="server"></asp:Label> -
                                <asp:Label ID="lblProveedorNombre" runat="server"></asp:Label>
                            </div>
                            <div id="divCambiarProveedor" runat="server" class="as-buttons-area">
                                <asp:LinkButton ID="lbtnCambiarProveedor" runat="server" Text="Cambiar Proveedor" CssClass="link"
                                    OnClick="lbtnCambiarProveedor_Click"></asp:LinkButton>
                            </div>
                        </div>
                        <div class="as-field descripcion">
                            <div class="as-label">Descripción:</div>
                            <div class="as-value">
                                <asp:Label ID="lblDescripcion" runat="server"></asp:Label>
                                <asp:TextBox ID="txbDescripcion" runat="server" MaxLength="255"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvDescripcion" runat="server" ControlToValidate="txbDescripcion" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Ingresa una descripción para la orden de compra" CssClass="as-error-message" ValidationGroup="Header"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field contacto">
                            <div class="as-label">Contacto:</div>
                            <div class="as-value">
                                <asp:Label ID="lblContacto" runat="server"></asp:Label>
                                <AntaresSoft:BuscarProveedorContacto runat="server" ID="BuscarProveedorContacto" />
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
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="as-header-row">
                            <div class="as-field terminos-pago">
                                <div class="as-label">Términos de pago:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblTerminosPago" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbTerminosPago" runat="server" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                            <div runat="server" class="as-field">
                                <div class="as-label">Orden de cliente relacionada:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblOrdenCompraRelacionadaCliente" runat="server"></asp:Label>
                                    <uc1:BuscarClienteInline runat="server" ID="BuscarClienteInline" BotonAgregar="false" 
                                        OnSeleccionado="BuscarClienteInline_Seleccionado" OnCancelado="BuscarClienteInline_Seleccionado" />
                                </div>
                            </div>
                            <div class="as-field orden-compra">
                                <div class="as-label">Orden de Compra:</div>
                                <div class="as-value">
                                    <asp:HiddenField ID="hfldOrdenCompraRelacionadaID" runat="server" Value="-1" />
                                    <asp:HiddenField ID="hfldPrevOrdenCompraRelacionadaNumero" runat="server" />
                                    <asp:Label ID="lblOrdenCompraRelacionada" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbOrdenCompraRelacionada" runat="server"></asp:TextBox>
                                    
                                </div>
                            </div>
                        </div>
                        <div class="as-header-row">
                            <div class="as-field importe">
                                <div class="as-label">Total recibido:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblTotalRecibido" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="as-field importe">
                                <div class="as-label">Pendiente por recibir:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblSaldoPorRecibir" runat="server"></asp:Label>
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
                            <div class="as-field porcentaje">
                                <div class="as-label">Descuento:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblDescuento" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbDescuento" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revDescuento" runat="server" 
                                        ControlToValidate="txbDescuento" CssClass="as-error-message" Display="Dynamic" 
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Header"
                                        SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div id="divImpuesto" runat="server" class="as-field porcentaje" >
                                <div id="divImpuestoPorcLectura" runat="server">
                                    <div class="as-label"><asp:Label ID="lblImpuestoLecturaLabel" runat="server" Text="IVA"></asp:Label> <asp:Label ID="Label1" runat="server"></asp:Label> <asp:Label ID="lblImpuestoPorc" runat="server"></asp:Label>%:</div>
                                    <div class="as-value"><asp:Label ID="lblImpuesto" runat="server"></asp:Label></div>
                                </div>
                                <div id="divImpuestoPorcEscritura" runat="server">
                                    <div class="as-label">Porcentaje <asp:Label ID="lblImpuestoEscrituraLabel" runat="server" Text="IVA"></asp:Label>:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbImpuesto" runat="server"></asp:TextBox> %
                                        <asp:RegularExpressionValidator ID="revImpuesto" runat="server" 
                                            ControlToValidate="txbImpuesto" CssClass="as-error-message" Display="Dynamic" 
                                            ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Header"
                                            SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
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
                                    <div class="as-field producto-codigo">
                                        <div class="as-label">Código Provedor:</div>
                                        <div class="as-value"><asp:TextBox ID="txbProductoCodigoProveedor" runat="server" MaxLength="50"></asp:TextBox></div>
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
                                        <div class="as-grid-column codigo">Código Proveedor</div>
                                        <div class="as-grid-column descripcion">Concepto</div>
                                        <div class="as-grid-column cantidad">Cantidad</div>
                                        <div class="as-grid-column unidad-medida">UM</div>
                                        <div class="as-grid-column importe">Precio Unit</div>
                                        <div class="as-grid-column importe">Total</div>
                                        <div class="as-grid-column estatus">Recibido</div>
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
                                            <div class="as-grid-column codigo">
                                                <div class="as-label">Código Provedor:</div>
                                                <div class="as-value"><asp:Label ID="lblCodigoProveedor" runat="server" Text='<%# Eval("CodigoProveedor") %>'></asp:Label></div>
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
                                                <div class="as-label">Total:</div>
                                                <div class="as-value"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.####}") %>' Visible='<%# !Convert.ToBoolean(Eval("EsNota")) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column estatus">
                                                <div class="as-label">Recibido:</div>
                                                <div class="as-value"><asp:Image ID="imgRecibido" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" Visible='<%# Eval("Recibido") %>' ToolTip="Recibido" /></div>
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
                                        <div class="as-grid-column as-buttons-area">
                                            <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" Visible='<%# !ReadOnly %>' />
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                </div>
                <div class="as-container-panel facturas-proveedor">
                    <div class="as-data-content">
                    <div class="as-content-section-title-bar">Facturas del Proveedor</div>
                        <asp:DataList ID="dlstFacturasProveedor" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstFacturasProveedor_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column codigo">Factura</div>
                                    <div class="as-grid-column importe">Total</div>
                                    <div class="as-grid-column as-buttons-area">&nbsp;</div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column codigo">
                                        <div class="as-label">Factura:</div>
                                        <div class="as-value"><asp:Label ID="lblFacturaNumero" runat="server" Text='<%# Eval("FacturaNumero") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Total:</div>
                                        <div class="as-value"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column as-buttons-area">
                                        <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" />
                                    </div>
                                </div>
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
