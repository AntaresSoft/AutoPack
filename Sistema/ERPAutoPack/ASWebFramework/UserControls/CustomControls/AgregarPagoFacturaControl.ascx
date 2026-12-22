<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AgregarPagoFacturaControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.AgregarPagoFacturaControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBoxSendEmail.ascx" TagPrefix="AntaresSoft" TagName="ASMessageBoxSendEmail" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarFactura.ascx" TagPrefix="uc1" TagName="BuscarFactura" %>
<div class="control-agregar-pagofactura">
    <asp:UpdatePanel ID="upDatos" runat="server">
        <ContentTemplate>
            <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows as-data-content">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnAgregarPago" Visible="false" CssClass="as-data-area as-clearfix">
                    <div class="as-data-section">
                        <div class="as-field fecha as-required">
                            <div class="as-label">Fecha de Pago:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbFechaPago" runat="server" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-field forma-pago as-required">
                            <div class="as-label">Forma de pago:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlFormaPago" runat="server" DataTextField="Descripcion" DataValueField="Clave" AutoPostBack="true" OnSelectedIndexChanged="ddlFormaPago_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvFormaPago" runat="server" ControlToValidate="ddlFormaPago" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                    ErrorMessage="Selecciona la forma de pago" CssClass="as-error-message" ValidationGroup="Guardar"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field moneda as-required">
                            <div class="as-label">Moneda:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave" AutoPostBack="true" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True" InitialValue="-1"
                                    ErrorMessage="Selecciona la moneda" CssClass="as-error-message" ValidationGroup="Guardar"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field tipo-cambio">
                            <div class="as-label">Tipo Cambio:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbTipoCambio" runat="server" Text="1" Enabled="false"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Valor inválido" ValidationGroup="Guardar" CssClass="as-error-message"
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field numero">
                            <div class="as-label">Referencia:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbReferencia" runat="server" MaxLength="100"></asp:TextBox>
                            </div>
                        </div>
                        <div id="divControles" runat="server" class="controles">
                            <div class="as-field botones">
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnEditar" runat="server" Text="Editar" OnClick="btnEditar_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Guardar" OnClick="btnGuardar_Click" />
                                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelar_Click" />
                                </div>
                            </div>
                            <div class="as-field importe total">
                                <div class="as-label">Total Pago:</div>
                                <div class="as-value"><asp:Label ID="lblTotal" runat="server"></asp:Label></div>
                            </div>
                        </div>
                    </div>
                    <div id="divDatosOrdBen" runat="server" visible="false" class="as-data-section info-factura">
                        <div class="as-field"><div class="as-label">Datos del Ordenante:</div></div>
                        <div class="datos-ord-ben">
                            <div class="as-field">
                                <asp:HiddenField ID="hfldCuentaOrdenante" runat="server" />
                                <div class="as-label">Cuenta de pago:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbCuentaOrdenante" runat="server" MaxLength="50"></asp:TextBox>
                                    <div class="as-input-notes">Número de cuenta con la que se realiza el pago</div>
                                    <asp:RegularExpressionValidator ID="revCuentaOrdenante" runat="server" ControlToValidate="txbCuentaOrdenante" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Cuenta inválida" CssClass="as-error-message" ValidationGroup="Guardar"
                                        ValidationExpression="^[a-zA-Z0-9_]{10,50}$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div id="divBancoOrdenante" runat="server" class="as-field">
                                <asp:HiddenField ID="hfldBancoOrdenante" runat="server" />
                                <div class="as-label">Nombre del banco:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbBancoOrdenante" runat="server" MaxLength="300"></asp:TextBox>
                                    <div class="as-input-notes">Nombre del banco ordenante</div>
                                </div>
                            </div>
                            <div class="as-field">
                                <asp:HiddenField ID="hfldRFCCuentaOrdenante" runat="server" />
                                <div class="as-label">RFC entidad emisora:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbRFCCuentaOrdenante" runat="server" MaxLength="13"></asp:TextBox>
                                    <div class="as-input-notes">RFC del banco o entidad emisora de la cuenta con la que se realiza el pago</div>
                                    <asp:RegularExpressionValidator ID="revRFCCuentaOrdenante" runat="server" ControlToValidate="txbRFCCuentaOrdenante" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="RFC inválido" ValidationGroup="Guardar" CssClass="as-error-message" 
                                        ValidationExpression="^xexx010101000|XEXX010101000|[A-Za-z&amp;Ññ]{3}[0-9]{2}(0[1-9]|1[012])(0[1-9]|[12][0-9]|3[01])[A-Za-z0-9]{2}[0-9Aa]$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div id="divBeneficiario" runat="server">
                            <div class="as-field"><div class="as-label">Datos del Beneficiario:</div></div>
                            <div class="datos-ord-ben">
                                <div class="as-field">
                                    <asp:HiddenField ID="hfldCuentaBeneficiario" runat="server" />
                                    <div class="as-label">Cuenta recibo pago:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbCuentaBeneficiario" runat="server" MaxLength="50"></asp:TextBox>
                                        <div class="as-input-notes">Número de cuenta donde se recibe el pago</div>
                                        <asp:RegularExpressionValidator ID="revCuentaBeneficiario" runat="server" ControlToValidate="txbCuentaBeneficiario" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="Cuenta inválida" CssClass="as-error-message" ValidationGroup="Guardar"
                                            ValidationExpression="^[a-zA-Z0-9_]{10,50}$" ></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <asp:HiddenField ID="hfldRFCCuentaBeneficiario" runat="server" />
                                    <div class="as-label">RFC entidad destino:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbRFCCuentaBeneficiario" runat="server" MaxLength="13"></asp:TextBox>
                                        <div class="as-input-notes">RFC de la entidad operadora de la cuenta donde se recibe el pago</div>
                                        <asp:RegularExpressionValidator ID="revRFCCuentaBeneficiario" runat="server" ControlToValidate="txbRFCCuentaBeneficiario" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="RFC inválido" ValidationGroup="Guardar" CssClass="as-error-message" 
                                            ValidationExpression="^([A-ZÑa-zñ]|\&)?[A-ZÑa-zñ]{3}[0-9]{2}(0[1-9]|1[0-2])([12][0-9]|0[1-9]|3[01])[A-Za-z0-9]{3}$" ></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="divAgregarPago" runat="server" class="as-data-section">
                        <div class="as-field uuid">
                            <asp:HiddenField ID="hfldFacturaID" runat="server" Value="-1" />
                            <div class="as-label">Factura:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbFactura" runat="server" AutoPostBack="true" OnTextChanged="txbFactura_TextChanged"></asp:TextBox>
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnBuscarFactura" runat="server" Text="Buscar" OnClick="btnBuscarFactura_Click" />
                                </div>
                                <uc1:BuscarFactura runat="server" id="BuscarFactura" OnSeleccionado="BuscarFactura_Seleccionado" />
                                <div class="as-input-notes">Ingresar folio, UUID o escanea código de barras</div>
                            </div>
                        </div>
                        <div class="as-field importe">
                            <div class="as-label">Importe:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbImportePago" runat="server" Text=""></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revImportePago" runat="server" ControlToValidate="txbImportePago" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Valor inválido" ValidationGroup="Guardar" CssClass="as-error-message"
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div id="divTipoCambioFactura" runat="server" class="as-field tipo-cambio">
                            <div class="as-label">Tipo Cambio:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbTipoCambioFactura" runat="server" Text="1"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revTipoCambioFactura" runat="server" ControlToValidate="txbTipoCambioFactura" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Valor inválido" ValidationGroup="Guardar" CssClass="as-error-message"
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                                <div class="as-input-notes">
                                    Tipo de cambio al día de pago.
                                </div>
                            </div>
                        </div>
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageFactura" runat="server"></asp:Label>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnAgregarPago" runat="server" Text="Agregar" ValidationGroup="Guardar" CssClass="as-btn-save" OnClick="btnAgregarPago_Click" />
                        </div>
                        <div id="divInfoFactura" runat="server" class="info-factura">
                            <div>
                                <div class="as-field uuid">
                                    <div class="as-label">UUID:</div>
                                    <div class="as-value"><asp:Label ID="lblUUIDFactura" runat="server"></asp:Label></div>
                                </div>
                            </div>
                            <div>
                                <div class="as-field importe">
                                    <div class="as-label">Total factura:</div>
                                    <div class="as-value"><asp:Label ID="lblTotalFactura" runat="server"></asp:Label></div>
                                </div>
                                <div class="as-field importe">
                                    <div class="as-label">Saldo:</div>
                                    <div class="as-value"><asp:Label ID="lblSaldoFactura" runat="server"></asp:Label></div>
                                </div>
                                <div class="as-field moneda">
                                    <div class="as-label">Moneda:</div>
                                    <div class="as-value"><asp:Label ID="lblMonedaFactura" runat="server"></asp:Label></div>
                                </div>
                                <div class="as-field importe">
                                    <div class="as-label">Tipo Cambio:</div>
                                    <div class="as-value"><asp:Label ID="lblTipoCambioFactura" runat="server"></asp:Label></div>
                                </div>
                                <div class="as-field numero">
                                    <div class="as-label">Parcialidad:</div>
                                    <div class="as-value"><asp:Label ID="lblParcialidadFactura" runat="server"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="divPagosFacturas" runat="server" class="as-data-section as-scroll-panel">
                        <asp:DataList ID="dlstPagosFacturas" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstPagosFacturas_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column numero">Factura</div>
                                    <div class="as-grid-column parcialidad">Parcialidad</div>
                                    <div class="as-grid-column importe">Importe</div>
                                    <div class="as-grid-column as-buttons-area"></div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSeleccionar" runat="server" CommandName="Editar">
                                    <div class="as-grid-row">
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                                        <div class="as-grid-column numero">
                                            <div class="as-label">Factura:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblFacturaNumero" runat="server" Text='<%# Eval("Factura.SerieNumero") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column parcialidad">
                                            <div class="as-label">Parcialidad:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblParcialidad" runat="server" Text='<%# Eval("Parcialidad") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Importe:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblFacturaImporte" runat="server" Text='<%# Eval("Importe", "{0:#,##0.00##}") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column as-buttons-area">
                                            <asp:Button ID="btnBorrar" runat="server" Text="Borrar" CommandName="Borrar" CssClass="as-btn-delete" />
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo pago" OnClick="btnNuevo_Click" />
                        <asp:Button ID="btnCerrar" runat="server" Text="Cerrar" CssClass="as-btn-cancel" OnClick="btnCerrar_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
</div>