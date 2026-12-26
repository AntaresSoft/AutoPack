<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="folios.aspx.cs" Inherits="ASWebFramework.configuration.folios" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/control-folios.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Control de Folios
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnSave" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSave_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-config-controlfolios">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <asp:Panel ID="pnlConfigs" runat="server" DefaultButton="btnSave2" CssClass="panel-configuraciones">
                    <div class="as-data-area">
                        <div class="as-data-instructions">
                            Configuración de los consecutivos de números de folio
                        </div>
                        <div class="as-field folios">
                            <div class="as-label">Clientes:</div>
                            <div class="as-value">
                                <div class="folios-numero">
                                    <asp:TextBox ID="txbClientes" runat="server"></asp:TextBox>
                                    <div class="as-input-notes">Siguiente número</div>
                                    <asp:RegularExpressionValidator ID="revClientes" runat="server" ControlToValidate="txbClientes" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" ValidationGroup="Folios"
                                        ValidationExpression="\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-field folios">
                            <div class="as-label">Proveedores:</div>
                            <div class="as-value">
                                <div class="folios-numero">
                                    <asp:TextBox ID="txbProveedores" runat="server"></asp:TextBox>
                                    <div class="as-input-notes">Siguiente número</div>
                                    <asp:RegularExpressionValidator ID="revProveedores" runat="server" ControlToValidate="txbProveedores" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" ValidationGroup="Folios"
                                        ValidationExpression="\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-field folio-serie">
                            <div class="as-label">Cotizaciones:</div>
                            <div class="as-value">
                                <div class="folios-serie">
                                    <asp:TextBox ID="txbCotizacionesSerie" runat="server" MaxLength="10"></asp:TextBox>
                                    <div class="as-input-notes">Serie</div>
                                </div>
                                <div class="folios-numero">
                                    <asp:TextBox ID="txbCotizaciones" runat="server"></asp:TextBox>
                                    <div class="as-input-notes">Siguiente folio</div>
                                    <asp:RegularExpressionValidator ID="revCotizaciones" runat="server" ControlToValidate="txbCotizaciones" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" ValidationGroup="Folios"
                                        ValidationExpression="\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-field folio-serie">
                            <div class="as-label">Ordenes de Compra:</div>
                            <div class="as-value">
                                <div class="folios-serie">
                                    <asp:TextBox ID="txbOrdenesCompraSerie" runat="server" MaxLength="10"></asp:TextBox>
                                    <div class="as-input-notes">Serie</div>
                                </div>
                                <div class="folios-numero">
                                    <asp:TextBox ID="txbOrdenesCompra" runat="server"></asp:TextBox>
                                    <div class="as-input-notes">Siguiente folio</div>
                                    <asp:RegularExpressionValidator ID="revOrdenesCompra" runat="server" ControlToValidate="txbOrdenesCompra" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" ValidationGroup="Folios"
                                        ValidationExpression="\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="as-subtitle">Facturación:</div>
                        <div class="as-field folio-serie">
                            <div class="as-label">Facturas:</div>
                            <div class="as-value">
                                <div class="folios-serie">
                                    <asp:TextBox ID="txbFacturasSerie" runat="server" MaxLength="10"></asp:TextBox>
                                    <div class="as-input-notes">Serie</div>
                                </div>
                                <div class="folios-numero">
                                    <asp:TextBox ID="txbFacturas" runat="server"></asp:TextBox>
                                    <div class="as-input-notes">Siguiente folio</div>
                                    <asp:RegularExpressionValidator ID="revFacturas" runat="server" ControlToValidate="txbFacturas" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" ValidationGroup="Folios"
                                        ValidationExpression="\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-field folio-serie">
                            <div class="as-label">Notas de Crédito:</div>
                            <div class="as-value">
                                <div class="folios-serie">
                                    <asp:TextBox ID="txbNotasCreditoSerie" runat="server" MaxLength="10"></asp:TextBox>
                                    <div class="as-input-notes">Serie</div>
                                </div>
                                <div class="folios-numero">
                                    <asp:TextBox ID="txbNotasCredito" runat="server"></asp:TextBox>
                                    <div class="as-input-notes">Siguiente folio</div>
                                    <asp:RegularExpressionValidator ID="rfvNotasCredito" runat="server" ControlToValidate="txbNotasCredito" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" ValidationGroup="Folios"
                                        ValidationExpression="\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div class="as-field folio-serie">
                            <div class="as-label">Comprobantes de Pago:</div>
                            <div class="as-value">
                                <div class="folios-serie">
                                    <asp:TextBox ID="txbComprobantesPagoSerie" runat="server" MaxLength="10"></asp:TextBox>
                                    <div class="as-input-notes">Serie</div>
                                </div>
                                <div class="folios-numero">
                                    <asp:TextBox ID="txbComprobantesPago" runat="server"></asp:TextBox>
                                    <div class="as-input-notes">Siguiente folio</div>
                                    <asp:RegularExpressionValidator ID="revComprobantesPago" runat="server" ControlToValidate="txbComprobantesPago" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" ValidationGroup="Folios"
                                        ValidationExpression="\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnSave2" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Folios" OnClick="btnSave_Click" />
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
