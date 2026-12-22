<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ComprobanteCFDIControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.ComprobanteCFDIControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarCliente.ascx" TagPrefix="uc1" TagName="BuscarCliente" %>
<div class="control-comprobantecfdi">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <uc1:ClienteControl runat="server" ID="ClienteControl" OnCanceled="ClienteControl_Canceled" OnSaved="ClienteControl_Saved" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title"><asp:Label ID="lblVentanaTitulo" runat="server" Text="Comprobante CFDI"></asp:Label></div>
                    <asp:Panel ID="pnlBuscarCliente" runat="server" CssClass="as-data-section" DefaultButton="btnBuscarCliente">
                        <div class="as-field buscar-cliente">
                            <div class="as-label">Cliente:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbBuscarCliente" runat="server"></asp:TextBox>
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnBuscarCliente" runat="server" Text="Buscar" OnClick="btnBuscarCliente_Click" />
                                </div>
                                <div id="divNotaBusqueda" runat="server" class="as-input-notes">Busca por nombre, rfc o nombre fiscal</div>
                            </div>
                        </div>
                        <div class="as-field">
                            <uc1:BuscarCliente runat="server" ID="BuscarCliente"
                                OnSeleccionado="BuscarCliente_Seleccionado"
                                OnNuevoCliente="BuscarCliente_NuevoCliente"
                                OnNoEncontrado="BuscarCliente_NoEncontrado" />
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnFacturaGlobal" runat="server" Text="Factura global" OnClick="btnFacturaGlobal_Click" />
                            <asp:Button ID="btnCancel1" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageInicio" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCrear" runat="server" CssClass="seccion" DefaultButton="btnSave">
                        <div class="as-data-section">
                            <div class="as-field">
                                <div class="as-label">Cliente:</div>
                                <div class="as-value"><asp:Label ID="lblNombre" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label"><asp:Label ID="lblRFCLabel" runat="server" Text="RFC"></asp:Label>:</div>
                                <div class="as-value"><asp:Label ID="lblRFC" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnEditarCliente" runat="server" Text="Editar" OnClick="btnEditarCliente_Click" />
                                    <asp:Button ID="btnCambiarCliente" runat="server" Text="Seleccionar otro" OnClick="btnCambiarCliente_Click" />
                                </div>
                            </div>
                        </div>
                        <div class="as-data-section">
                            <div id="divInformacionGlobalDatos" runat="server">
                                <div class="as-field info-global as-required">
                                    <div class="as-label">Periodicidad:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlPeriodicidad" runat="server" DataTextField="Descripcion" DataValueField="Clave"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlPeriodicidad_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvPeriodicidad" runat="server" ControlToValidate="ddlPeriodicidad" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                            ErrorMessage="Selecciona la periodicidad" ValidationGroup="Crear" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="as-field info-global as-required">
                                    <div class="as-label">Meses:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlMeses" runat="server" DataTextField="Descripcion" DataValueField="Clave">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvMeses" runat="server" ControlToValidate="ddlMeses" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                            ErrorMessage="Selecciona los meses" ValidationGroup="Crear" CssClass="as-error-message" ></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="as-field info-global as-required">
                                    <div class="as-label">Año:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbAño" runat="server" MaxLength="4" CssClass="año"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvAño" runat="server" ControlToValidate="txbAño" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="Ingresa el año de la factura global" ValidationGroup="Crear" CssClass="as-error-message" ></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revAño" runat="server"  ControlToValidate="txbAño" Display="Dynamic" SetFocusOnError="True"
                                            ValidationExpression="^\d\d\d\d$" ErrorMessage="Valor inválido" ValidationGroup="Crear" CssClass="as-error-message"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                            <div id="divMoneda" runat="server" class="as-field moneda as-required">
                                <div class="as-label">Moneda:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True" InitialValue="-1"
                                        ErrorMessage="Selecciona la moneda" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div id="divTipoCambio" runat="server" class="as-field tipo-cambio">
                                <div class="as-label">Tipo de cambio:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbTipoCambio" runat="server" Text="1" Enabled="false"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" ValidationGroup="Crear" CssClass="as-error-message"
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div id="divMetodoPago" runat="server" class="as-field as-required">
                                <div class="as-label">Método de pago:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlMetodoPago" runat="server" DataTextField="Descripcion" DataValueField="Clave" 
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlMetodoPago_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvMetodoPago" runat="server" ControlToValidate="ddlMetodoPago" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                        ErrorMessage="Selecciona el método de pago" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div id="divFormaPago" runat="server" class="as-field as-required">
                                <div class="as-label">Forma de pago:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlFormaPago" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvFormaPago" runat="server" ControlToValidate="ddlFormaPago" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                        ErrorMessage="Selecciona la forma de pago" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div id="divCondicionesPago" runat="server" class="as-field descripcion">
                                <div class="as-label">Condiciones de pago:</div>
                                <div class="as-value"><asp:TextBox ID="txbCondicionesPago" runat="server" MaxLength="1000"></asp:TextBox></div>
                            </div>
                            <div id="divExportacion" runat="server" class="as-field">
                                <div class="as-label">Exportación:</div>
                                <div class="as-value"><asp:DropDownList ID="ddlExportacion" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList></div>
                            </div>
                            <div id="divUsoCfdi" runat="server" class="as-field as-required">
                                <div class="as-label">Uso del CFDI:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlUsoCfdi" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvUsoCfdi" runat="server" ControlToValidate="ddlUsoCfdi" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                        ErrorMessage="Selecciona el uso del CFDI" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div id="divTipoRelacion" runat="server" class="as-field as-required">
                                <div class="as-label">Tipo de relación:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlTipoRelacion" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvTipoRelacion" runat="server" ControlToValidate="ddlTipoRelacion" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                        ErrorMessage="Selecciona el tipo de relación de la nota de crédito" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-data-spacer"></div>
                            <div id="divVendedor" runat="server" class="as-field vendedor">
                                <div class="as-label">Vendedor:</div>
                                <div class="as-value"><asp:DropDownList ID="ddlVendedor" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList></div>
                            </div>
                            <div id="divOrdenCompra" runat="server" class="as-field orden-compra">
                                <div class="as-data-spacer"></div>
                                <div class="as-label">Orden de compra:</div>
                                <div class="as-value"><asp:TextBox ID="txbOrdenCompra" runat="server" MaxLength="100"></asp:TextBox></div>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                            <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Crear" CssClass="as-btn-save" OnClick="btnSave_Click" />
                            <asp:Button ID="btnCancel2" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageCrear" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>