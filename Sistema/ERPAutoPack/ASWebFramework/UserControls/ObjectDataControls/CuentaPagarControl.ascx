<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CuentaPagarControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.CuentaPagarControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/CustomControls/SeleccionarProveedorControl.ascx" TagPrefix="uc1" TagName="SeleccionarProveedorControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProveedorControl.ascx" TagPrefix="uc1" TagName="ProveedorControl" %>
<%@ Register Src="~/UserControls/CustomControls/AdjuntarArchivosControl.ascx" TagPrefix="uc1" TagName="AdjuntarArchivosControl" %>
<div class="control-cuenta-pagar">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <uc1:SeleccionarProveedorControl runat="server" ID="SeleccionarProveedorControl" 
                OnProveedorSeleccionado="SeleccionarProveedorControl_ProveedorSeleccionado"
                OnNuevoProveedor="SeleccionarProveedorControl_NuevoProveedor"/>
            <uc1:ProveedorControl runat="server" ID="ProveedorControl" OnSaved="ProveedorControl_Saved" OnCanceled="ProveedorControl_Canceled" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Cuenta por Pagar</div>
                    <div class="as-field nombre as-required">
                        <div class="as-label">Proveedor:</div>
                        <div class="as-value">
                            <asp:HiddenField ID="hfldProveedoID" runat="server" Value="-1" />
                            <asp:Label ID="lblProveedor" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="as-field descripcion">
                        <div class="as-label">Descripción:</div>
                        <div class="as-value"><asp:TextBox ID="txbDescripcion" runat="server" MaxLength="255"></asp:TextBox></div>
                    </div>
                    <div class="as-container-panel-horizontal">
                        <div class="as-field numero as-required">
                            <div class="as-label">Factura:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbFactura" runat="server" MaxLength="100"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvFactura" runat="server" ControlToValidate="txbFactura" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="La factura es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field fecha as-required">
                            <div class="as-label">Fecha de emisión:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbFechaEmision" runat="server" TextMode="Date" AutoPostBack="true" OnTextChanged="txbFechaEmision_TextChanged"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvFechaEmision" runat="server" ControlToValidate="txbFechaEmision" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="La fecha de emisión es requeida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field estatus">
                            <div class="as-label">Estatus:</div>
                            <div class="as-value"><asp:Label ID="lblEstatus" runat="server"></asp:Label></div>
                        </div>
                    </div>
                    <div class="as-container-panel-horizontal">
                        <div class="as-field importe as-required">
                            <div class="as-label">Monto:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbTotal" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revTotal" runat="server" 
                                    ControlToValidate="txbTotal" CssClass="as-error-message" Display="Dynamic" 
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                    SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvTotal" runat="server" ControlToValidate="txbTotal" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="El monto es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field select as-required">
                            <div class="as-label">Moneda:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlMoneda" runat="server" DataTextField="Clave" DataValueField="ID"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True"
                                    InitialValue="-1" ErrorMessage="La moneda es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field fecha">
                            <div class="as-label">Programación de pago:</div>
                            <div class="as-value"><asp:TextBox ID="txbFechaProgramadaPago" runat="server" TextMode="Date"></asp:TextBox></div>
                        </div>
                    </div>
                    <div class="as-container-panel-horizontal">
                        <div class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value">&nbsp;</div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value">&nbsp;</div>
                        </div>
                        <div class="as-field fecha">
                            <div class="as-label">Fecha pagado:</div>
                            <div class="as-value"><asp:Label ID="lblFechaPagado" runat="server"></asp:Label></div>
                        </div>
                    </div>
                    <AntaresSoft:ASTabs ID="Tabs" runat="server" OnSelected="Tabs_Selected" />
                    <div id="divTabPagos" runat="server">
                        <div class="as-container-panel-horizontal">
                            <div class="as-field importe">
                                <div class="as-label">Pago:</div>
                                <div class="as-value"><asp:Label ID="lblPago" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field importe">
                                <div class="as-label">Saldo:</div>
                                <div class="as-value"><asp:Label ID="lblSaldo" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div id="divPagos" runat="server" class="as-data-content as-scroll-panel panel-pagos">
                            <div class="as-subtitle">Pagos:</div>
                            <asp:DataList ID="dlstPagos" runat="server" CssClass="as-data-grid"
                                OnItemCommand="dlstPagos_ItemCommand">
                                <HeaderStyle CssClass="as-grid-header" />
                                <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                                <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                                <HeaderTemplate>
                                    <div class="as-grid-row">
                                        <div class="as-grid-column fecha">Fecha pago</div>
                                        <div class="as-grid-column importe">Monto</div>
                                        <div class="as-grid-column moneda">&nbsp;</div>
                                        <div class="as-grid-column tipo-cambio">Tipo cambio</div>
                                        <div class="as-grid-column referencia">Referencia</div>
                                        <div class="as-grid-column as-buttons-area">&nbsp;</div>

                                    </div>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                        <div class="as-grid-row">
                                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                            <div class="as-grid-column fecha">
                                                <div class="as-label">Fecha Pago:</div>
                                                <div class="as-value"><asp:Label ID="lblFechaPago" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("FechaPago", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column importe">
                                                <div class="as-label">Importe:</div>
                                                <div class="as-value"><asp:Label ID="lblImporte" runat="server" Text='<%# Eval("Importe", "{0:#,##0.00}") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column moneda">
                                                <div class="as-label">Moneda:</div>
                                                <div class="as-value"><asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("Moneda.Clave") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column tipo-cambio">
                                                <div class="as-label">Tipo cambio:</div>
                                                <div class="as-value"><asp:Label ID="lblTipoCambio" runat="server" Text='<%# Eval("TipoCambio", "{0:#,##0.00}") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column referencia">
                                                <div class="as-label">Referencia:</div>
                                                <div class="as-value"><asp:Label ID="lblReferencia" runat="server" Text='<%# Eval("Referencia") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column as-buttons-area">
                                                <div class="as-label">&nbsp;</div>
                                                <div class="as-value">
                                                    <asp:Button ID="btnDeletePago" runat="server" Text="Borrar" CssClass="as-btn-delete" CommandName="Delete" Visible="<%# !ReadOnly %>" />
                                                </div>
                                            </div>
                                        </div>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>
                        </div>
                    </div>
                    <div id="divTabArchivos" runat="server" visible="false">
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
                                                <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" Visible='<%# !ReadOnly %>' />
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
                        <asp:Button ID="btnAddPago" runat="server" Text="Agregar pago" OnClick="btnAddPago_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        <asp:Button ID="btnCancelCuenta" runat="server" Text="Cancelar cuenta" CssClass="as-btn-delete" OnClick="btnCancelCuenta_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDelete_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlAddPago" runat="server" DefaultButton="btnSavePago" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Agregar pago</div>
                    <div class="as-container-panel-horizontal">
                        <div class="as-field">
                            <div class="as-label">Monto total:</div>
                            <div class="as-value"><asp:Label ID="lblPagoTotal" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Saldo:</div>
                            <div class="as-value"><asp:Label ID="lblPagoSaldo" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Moneda:</div>
                            <div class="as-value"><asp:Label ID="lblPagoMoneda" runat="server"></asp:Label></div>
                        </div>
                    </div>
                    <div class="as-data-spacer"></div>
                    <div class="as-container-panel-horizontal">
                        <div class="as-field fecha as-required">
                            <div class="as-label">Fecha de pago:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbFechaPago" runat="server" TextMode="Date"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvFechaPago" runat="server" ControlToValidate="txbFechaPago" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="La fecha de pago es requeida" ValidationGroup="AddPago" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field importe as-required">
                            <div class="as-label">Importe del pago:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbPago" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revPago" runat="server" 
                                    ControlToValidate="txbPago" CssClass="as-error-message" Display="Dynamic" 
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="AddPago"
                                    SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvPago" runat="server" ControlToValidate="txbPago" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="El importe es requerido" ValidationGroup="AddPago" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field select as-required">
                            <div class="as-label">Moneda de pago:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlPagoMoneda" runat="server" DataTextField="Clave" DataValueField="ID"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlPagoMoneda_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvPagoMoneda" runat="server" ControlToValidate="ddlPagoMoneda" Display="Dynamic" SetFocusOnError="True"
                                    InitialValue="-1" ErrorMessage="La moneda es requerida" ValidationGroup="AddPago" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field tipo-cambio">
                            <div class="as-label">Tipo de cambio:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbPagoTipoCambio" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="as-container-panel-horizontal">
                        <div class="as-field referencia">
                            <div class="as-label">Referencia:</div>
                            <div class="as-value"><asp:TextBox ID="txbPagoReferencia" runat="server" MaxLength="100"></asp:TextBox></div>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnSavePago" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="AddPago" OnClick="btnSavePago_Click" />
                        <asp:Button ID="btnCancelPago" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelPago_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageAddPago" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <uc1:AdjuntarArchivosControl runat="server" ID="AdjuntarArchivosControl"
                    OnArchivoAdjuntado="AdjuntarArchivosControl_ArchivoAdjuntado" OnMessageReturned="AdjuntarArchivosControl_MessageReturned" OnCerrado="AdjuntarArchivosControl_Cerrado" />
        </ContentTemplate>
    </asp:UpdatePanel>
</div>