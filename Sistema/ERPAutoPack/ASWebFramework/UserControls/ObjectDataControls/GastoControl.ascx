<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GastoControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.GastoControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/CustomControls/AdjuntarArchivosControl.ascx" TagPrefix="uc1" TagName="AdjuntarArchivosControl" %>
<%@ Register Src="~/UserControls/CustomControls/SeleccionarProductoControl.ascx" TagPrefix="uc1" TagName="SeleccionarProductoControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarClienteInline.ascx" TagPrefix="uc1" TagName="BuscarClienteInline" %>
<div class="control-gasto">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title">Gastos</div>
                    <div class="as-data-section">
                        <div id="divNumero" runat="server" class="as-field numero-control">
                            <div class="as-value"># <asp:Label ID="lblNumero" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-container-panel-horizontal">
                            <div class="as-field fecha as-required">
                                <div class="as-label">Fecha:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbFecha" runat="server" TextMode="Date"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="txbFecha" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="La fecha es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field concepto as-required">
                                <div class="as-label">Concepto:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbConcepto" runat="server" MaxLength="255"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvConcepto" runat="server" ControlToValidate="txbConcepto" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="El concepto es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-container-panel-horizontal">
                            <div class="as-field importe as-required">
                                <div class="as-label">Subtotal:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbSubtotal" runat="server" AutoPostBack="true" OnTextChanged="Importe_TextChanged"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revSubtotal" runat="server" 
                                        ControlToValidate="txbSubtotal" CssClass="as-error-message" Display="Dynamic" 
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                        SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="rfvSubtotal" runat="server" ControlToValidate="txbSubtotal" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="El subtotal es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field porcentaje as-required">
                                <div class="as-label">IVA:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbIVA" runat="server" AutoPostBack="true" OnTextChanged="Importe_TextChanged"></asp:TextBox> %
                                    <asp:RegularExpressionValidator ID="revIVA" runat="server" 
                                        ControlToValidate="txbIVA" CssClass="as-error-message" Display="Dynamic" 
                                        ValidationExpression="(100|\d\d|\d)(\.\d{1,2})?" ValidationGroup="Data"
                                        SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="rfvIVA" runat="server" ControlToValidate="txbIVA" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="El IVA es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field importe as-required">
                                <div class="as-label">Total:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbTotal" runat="server" AutoPostBack="true" OnTextChanged="Importe_TextChanged"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTotal" runat="server" 
                                        ControlToValidate="txbTotal" CssClass="as-error-message" Display="Dynamic" 
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                        SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="rfvTotal" runat="server" ControlToValidate="txbTotal" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="El total es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-container-panel-horizontal">
                            <div id="divMoneda" runat="server" class="as-field moneda as-required">
                                <div class="as-label">Moneda:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True" InitialValue="-1"
                                        ErrorMessage="Selecciona la moneda" CssClass="as-error-message" ValidationGroup="Data"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div id="divTipoCambio" runat="server" class="as-field tipo-cambio">
                                <div class="as-label">Tipo de cambio:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbTipoCambio" runat="server" Text="1" Enabled="false"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" ValidationGroup="Data" CssClass="as-error-message"
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-container-panel-horizontal">
                            <div class="as-field cliente">
                                <div class="as-label">Cliente:</div>
                                <div class="as-value">
                                    <uc1:BuscarClienteInline runat="server" id="BuscarClienteInline" OnClick="BuscarClienteInline_Click" />
                                </div>
                            </div>
                        </div>
                        <div class="as-container-panel-horizontal">
                            <div class="as-field folio">
                                <div class="as-label">Factura:</div>
                                <div class="as-value">
                                    <asp:HiddenField ID="hfldFacturaID" runat="server" />
                                    <asp:TextBox ID="txbFacturaFolio" runat="server" MaxLength="100"></asp:TextBox>
                                </div>
                            </div>
                            <div class="as-field num-parte icon-button">
                                <div class="as-label">Número Parte:</div>
                                <div class="as-value">
                                    <asp:HiddenField ID="hfldFacturaDetalleID" runat="server" />
                                    <asp:HiddenField ID="hfldProductoID" runat="server" />
                                    <asp:TextBox ID="txbProductoCodigo" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:ImageButton ID="ibtnBuscarProducto" runat="server" ImageUrl="~/resources/images/search-icon.png" ToolTip="Buscar"
                                        OnClick="ibtnBuscarProducto_Click"/>
                                </div>
                            </div>
                            <div class="as-field folio">
                                <div class="as-label">Orden de Compra:</div>
                                <div class="as-value">
                                    <asp:HiddenField ID="hfldOrdenCompraID" runat="server" />
                                    <asp:TextBox ID="txbOrdenCompraFolio" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div id="divCostoUnitario" runat="server" class="as-container-panel-horizontal">
                            <div class="as-field importe">
                                <div class="as-label">Costo Unitario:</div>
                                <div class="as-value"><asp:Label ID="lblCostoUnitario" runat="server"></asp:Label> </div>
                            </div>
                            <div class="as-field numerico">
                                <div class="as-label">Cantidad:</div>
                                <div class="as-value"><asp:Label ID="lblCantidad" runat="server"></asp:Label> </div>
                            </div>
                        </div>
                    </div>
                    <div id="divTabArchivos" runat="server" visible="false" class="as-data-section">
                        <div class="as-subtitle">Archivos</div>
                        <div class="as-field add">
                            <div class="as-buttons-area">
                                <asp:Button ID="btnAdjuntarArchivo" runat="server" Text="Adjuntar archivo" OnClick="btnAdjuntarArchivo_Click" />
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
                                                <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" />
                                            </div>
                                        </div>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        <asp:Button ID="btnCancelGasto" runat="server" Text="Cancelar gasto" CssClass="as-btn-delete" OnClick="btnCancelGasto_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <uc1:SeleccionarProductoControl runat="server" ID="SeleccionarProductoControl"
                OnClick="SeleccionarProductoControl_Click" OnProductoSeleccionado="SeleccionarProductoControl_ProductoSeleccionado"/>
            <uc1:AdjuntarArchivosControl runat="server" ID="AdjuntarArchivosControl"
                OnArchivoAdjuntado="AdjuntarArchivosControl_ArchivoAdjuntado" OnMessageReturned="AdjuntarArchivosControl_MessageReturned" OnCerrado="AdjuntarArchivosControl_Cerrado" />
        </ContentTemplate>
    </asp:UpdatePanel>
</div>