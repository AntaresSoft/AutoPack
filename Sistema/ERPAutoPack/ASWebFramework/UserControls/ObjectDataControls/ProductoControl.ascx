<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ProductoControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.ProductoControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProductoSAT.ascx" TagPrefix="uc1" TagName="BuscarProductoSAT" %>
<%@ Register Src="~/UserControls/ASUserControls/ASTabs.ascx" TagPrefix="uc1" TagName="ASTabs" %>
<%@ Register Src="~/UserControls/ObjectDataControls/UnidadMedidaControl.ascx" TagPrefix="uc1" TagName="UnidadMedidaControl" %>
<%@ Register Src="~/UserControls/CustomControls/ProductoUnidadesMedidaControl.ascx" TagPrefix="uc1" TagName="ProductoUnidadesMedidaControl" %>
<div class="control-producto">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title">Producto/Servicio</div>
                    <uc1:ASTabs ID="Tabs" runat="server" OnSelected="Tabs_Selected" />
                    <div id="divTabGeneral" runat="server">
                        <div class="as-field codigo">
                            <div class="as-label">Código:</div>
                            <div class="as-value"><asp:TextBox ID="txbCodigo" runat="server" MaxLength="50"></asp:TextBox></div>
                        </div>
                        <div class="as-field nombre as-required">
                            <div class="as-label">Nombre:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbNombre" runat="server" TextMode="MultiLine"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txbNombre" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="El nombre es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div id="divActivo" runat="server" class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value"><asp:CheckBox ID="chbActivo" runat="server" Text="Activo" /></div>
                        </div>
                        <div class="as-field unidad-medida icon-button">
                            <div class="as-label">UM:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlUnidadMedidaSalida" runat="server" DataTextField="Abreviacion" DataValueField="ID"></asp:DropDownList>
                                <asp:ImageButton ID="ibtnAgregarUnidadMedida" runat="server" ImageUrl="~/resources/images/add-icon.png" ToolTip="Agregar"
                                    OnClick="ibtnAgregarUnidadMedida_Click"/>
                                <div class="as-input-notes">Unidad de medida principal</div>
                            </div>
                        </div>
                        <div id="divAgregarUnidadesMedida" runat="server" class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value"><asp:LinkButton ID="lbtnUnidadesMedida" runat="server" Text="Agregar otras unidades de medida" CssClass="link"
                                OnClick="lbtnUnidadesMedida_Click"></asp:LinkButton></div>
                        </div>
                        <div class="as-field importe">
                            <div class="as-label">Precio Unitario:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbPrecioUnitario" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revPrecioUnitario" runat="server" 
                                    ControlToValidate="txbPrecioUnitario" CssClass="as-error-message" Display="Dynamic" 
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                    SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field select as-required">
                            <div class="as-label">Moneda:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlMonedaPrecio" runat="server" DataTextField="Clave" DataValueField="ID"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvMonedaPrecio" runat="server" ControlToValidate="ddlMonedaPrecio" Display="Dynamic" SetFocusOnError="True"
                                    InitialValue="" ErrorMessage="La moneda es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field importe" runat="server" visible="false">
                            <div class="as-label">Costo Unitario:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbCostoUnitario" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revCostoUnitario" runat="server" 
                                    ControlToValidate="txbCostoUnitario" CssClass="as-error-message" Display="Dynamic" 
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                    SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnHistorialCostos" runat="server" Text="Ver historial" OnClick="btnHistorialCostos_Click" />
                                </div>
                                <div class="as-input-notes">Ultimo costo</div>
                            </div>
                        </div>
                        <div class="as-field select as-required" runat="server" visible="false">
                            <div class="as-label">Moneda:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlMonedaCosto" runat="server" DataTextField="Clave" DataValueField="ID"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvMonedaCosto" runat="server" ControlToValidate="ddlMonedaCosto" Display="Dynamic" SetFocusOnError="True"
                                    InitialValue="" ErrorMessage="La moneda es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div id="divCodigoSat" runat="server" class="as-field codigo buscador-on-top">
                            <uc1:BuscarProductoSAT runat="server" ID="BuscarProductoSAT" OnSeleccionado="BuscarProductoSAT_Seleccionado" OnClick="BuscarProductoSAT_Click" />
                            <div class="as-label">Código SAT:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbCatClaveProdServ" runat="server" MaxLength="8" Enabled="false"></asp:TextBox>
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnBuscarClaveProdServ" runat="server" Text="Buscar" OnClick="btnBuscarClaveProdServ_Click" />
                                </div>
                                <div class="as-input-notes">
                                    <asp:Label ID="lblCatClaveProdServDesc" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="divTabInventario" runat="server" visible="false">
                        <div id="divAplicarInventario" runat="server" class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value">
                                <asp:CheckBox ID="chbAplicarInventario" runat="server" Text="¿Usar producto con inventario?"
                                    AutoPostBack="true" OnCheckedChanged="chbAplicarInventario_CheckedChanged"/>
                            </div>
                        </div>
                        <div class="as-field numerico">
                            <div class="as-label">Mínimo:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbMinimo" runat="server"></asp:TextBox> <asp:Label ID="lblMinimoUM" runat="server"></asp:Label>
                                <asp:RegularExpressionValidator ID="revMinimo" runat="server" ControlToValidate="txbMinimo" Display="Dynamic" SetFocusOnError="True" 
                                    ErrorMessage="Valor inválido" ValidationGroup="Data" CssClass="as-error-message"
                                    ValidationExpression="^\d*" ></asp:RegularExpressionValidator>
                                <div class="as-input-notes">Mínimo stock en almacén</div>
                            </div>
                        </div>
                        <div class="as-field numerico">
                            <div class="as-label">Maximo:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbMaximo" runat="server"></asp:TextBox> <asp:Label ID="lblMaximoUM" runat="server"></asp:Label>
                                <asp:RegularExpressionValidator ID="revMaximo" runat="server" ControlToValidate="txbMaximo" Display="Dynamic" SetFocusOnError="True" 
                                    ErrorMessage="Valor inválido" ValidationGroup="Data" CssClass="as-error-message"
                                    ValidationExpression="^\d*" ></asp:RegularExpressionValidator>
                                <div class="as-input-notes">Máximo stock en almacén</div>
                            </div>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDelete_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlHistorialCostos" runat="server" CssClass="as-data-area historial-costos" Visible="false">
                    <div class="as-title">Historial de costos</div>
                    <AntaresSoft:ASPageControl runat="server" ID="ASPageControlHistorialCostos" PageSize="10" OnPageChanged="ASPageControlHistorialCostos_PageChanged" />
                    <div class="as-data-content as-scroll-panel">
                        <asp:DataList ID="dlstHistorialCostos" runat="server" CssClass="as-data-grid">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column fecha">Fecha</div>
                                    <div class="as-grid-column almacen">Almacen</div>
                                    <div class="as-grid-column importe">Costo</div>
                                    <div class="as-grid-column moneda">&nbsp;</div>
                                        <div class="as-grid-column numerico">Cantidad</div>
                                    <div class="as-grid-column unidad-medida">UM</div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha:</div>
                                        <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Convert.ToDateTime(Eval("Fecha"))) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column almacen">
                                        <div class="as-label">Almacen:</div>
                                        <div class="as-value"><asp:Label ID="lblAlmacen" runat="server" Text='<%# Eval("Almacen") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Costo:</div>
                                        <div class="as-value"><asp:Label ID="lblCosto" runat="server" Text='<%# Eval("Costo", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column moneda">
                                        <div class="as-label">Moneda:</div>
                                        <div class="as-value"><asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("MonedaClave") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column numerico">
                                        <div class="as-label">Cantidad:</div>
                                        <div class="as-value"><asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("Cantidad", "{0:#,##0.####}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column unidad-medida">
                                        <div class="as-label">UM:</div>
                                        <div class="as-value"><asp:Label ID="lblUnidadMedida" runat="server" Text='<%# Eval("UnidadMedida") %>'></asp:Label></div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                    <div class="as-data-spacer"></div>
                    <div class="as-field">
                        <div class="as-buttons-area">
                            <asp:Button ID="btnCerrarHistorialCostos" runat="server" Text="Cerrar" CssClass="as-btn-cancel" OnClick="btnCerrarHistorialCostos_Click" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <uc1:UnidadMedidaControl runat="server" ID="UnidadMedidaControl" OnClick="UnidadMedidaControl_Click" OnSaved="UnidadMedidaControl_Saved" />
            <uc1:ProductoUnidadesMedidaControl runat="server" id="ProductoUnidadesMedidaControl" OnClick="ProductoUnidadesMedidaControl_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</div>