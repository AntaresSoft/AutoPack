<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CotizacionControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.CotizacionControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarCliente.ascx" TagPrefix="uc1" TagName="BuscarCliente" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarClienteContacto.ascx" TagPrefix="uc1" TagName="BuscarClienteContacto" %>
<div class="control-cotizacion">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <uc1:ClienteControl runat="server" ID="ClienteControl" OnCanceled="ClienteControl_Canceled" OnSaved="ClienteControl_Saved" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title">Crear Nueva Cotización</div>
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
                            <asp:Button ID="btnCancelCrear" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageBuscar" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCrear" runat="server" CssClass="as-data-section" DefaultButton="btnCrearCotizacion">
                        <div class="as-data-section">
                            <div class="as-field">
                                <div class="as-label">Cliente:</div>
                                <div class="as-value"><asp:Label ID="lblNombre" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Teléfono:</div>
                                <div class="as-value"><asp:Label ID="lblTelefono" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Correo:</div>
                                <div class="as-value"><asp:Label ID="lblCorreo" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="as-data-section">
                            <div class="as-field">
                                <div class="as-label">Creado por:</div>
                                <div class="as-value"><asp:Label ID="lblCreadoPor" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field descripcion as-required">
                                <div class="as-label">Breve descripción:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbDescripcion" runat="server" MaxLength="255"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvDescripcion" runat="server" ControlToValidate="txbDescripcion" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Ingresa una descripción para la cotización" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field contacto">
                                <div class="as-label">Contacto:</div>
                                <div class="as-value">
                                    <asp:HiddenField ID="hfldClienteContactoID" runat="server" Value="-1" />
                                    <uc1:BuscarClienteContacto runat="server" ID="BuscarClienteContacto" OnSeleccionado="BuscarClienteContacto_Seleccionado" />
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
                            <div class="as-field porcentaje">
                                <div class="as-label">Porcentaje <asp:Label ID="lblImpuestoLabel" runat="server" Text="IVA"></asp:Label>:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbImpuesto" runat="server"></asp:TextBox> %
                                    <asp:RegularExpressionValidator ID="revImpuesto" runat="server" 
                                        ControlToValidate="txbImpuesto" CssClass="as-error-message" Display="Dynamic" 
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Crear"
                                        SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field vigencia">
                                <div class="as-label">Vigencia:</div>
                                <div class="as-value"><asp:TextBox ID="txbVigencia" runat="server" MaxLength="50"></asp:TextBox></div>
                            </div>
                            <div class="as-field tiempo-entrega">
                                <div class="as-label">Tiempo de entrega:</div>
                                <div class="as-value"><asp:TextBox ID="txbTiempoEntrega" runat="server" MaxLength="50"></asp:TextBox></div>
                            </div>
                            <div class="as-field terminos-pago">
                                <div class="as-label">Términos de pago:</div>
                                <div class="as-value"><asp:TextBox ID="txbTerminosPago" runat="server" MaxLength="50"></asp:TextBox></div>
                            </div>
                            <div class="as-field condiciones-entrega">
                                <div class="as-label">Condiciones de entrega:</div>
                                <div class="as-value"><asp:TextBox ID="txbCondicionesEntrega" runat="server" MaxLength="50"></asp:TextBox></div>
                            </div>
                            <div class="as-field vendedor">
                                <div class="as-label">Vendedor:</div>
                                <div class="as-value"><asp:DropDownList ID="ddlVendedor" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList></div>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                            <asp:Button ID="btnCrearCotizacion" runat="server" Text="Guardar" ValidationGroup="Crear" CssClass="as-btn-save" OnClick="btnCrearCotizacion_Click" />
                            <asp:Button ID="btnCambiarCliente" runat="server" Text="Seleccionar otro cliente" OnClick="btnCambiarCliente_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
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