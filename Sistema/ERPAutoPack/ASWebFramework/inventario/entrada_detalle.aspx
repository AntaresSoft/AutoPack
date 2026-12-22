<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="entrada_detalle.aspx.cs" Inherits="ASWebFramework.inventario.entrada_detalle" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProducto.ascx" TagPrefix="uc1" TagName="BuscarProducto" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/entradas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Entrada - Detalle
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnProcesar" runat="server" Text="Procesar" CssClass="as-btn-save" OnClick="btnProcesar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-delete" OnClick="btnCancelar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-inventarios page-entradas-salidas">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <asp:Panel ID="pnlHeader" runat="server" CssClass="as-data-header" DefaultButton="btnEditHeader">
                    <div class="as-data-area">
                        <div class="as-field folio">
                            <div class="as-label">Entrada #:</div>
                            <div class="as-value"><asp:Label ID="lblNumero" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field fecha">
                            <div class="as-label">Fecha:</div>
                            <div class="as-value"><asp:Label ID="lblFecha" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field usuario">
                            <div class="as-label">Agregado por:</div>
                            <div class="as-value"><asp:Label ID="lblCreadoPor" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field referencia">
                            <div class="as-label">Referencia:</div>
                            <div class="as-value">
                                <asp:Label ID="lblReferencia" runat="server"></asp:Label>
                                <asp:TextBox ID="txbReferencia" runat="server" MaxLength="50"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-field notas">
                            <div class="as-label">Nota:</div>
                            <div class="as-value">
                                <asp:Label ID="lblNota" runat="server"></asp:Label>
                                <asp:TextBox ID="txbNota" runat="server" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="as-container-panel-horizontal">
                            <div class="as-field">
                                <div class="as-label">Origen:</div>
                                <div class="as-value"><asp:Label ID="lblOrigen" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Estatus:</div>
                                <div class="as-value"><asp:Label ID="lblEstatus" runat="server"></asp:Label></div>
                            </div>
                            <div id="divProcesado" runat="server" class="as-field">
                                <div class="as-field">
                                    <div class="as-label">Fecha procesado:</div>
                                    <div class="as-value"><asp:Label ID="lblFechaProcesado" runat="server"></asp:Label></div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Procesado por:</div>
                                    <div class="as-value"><asp:Label ID="lblProcesadoPor" runat="server"></asp:Label></div>
                                </div>
                            </div>
                            <div id="divCancelado" runat="server" class="as-field">
                                <div class="as-field">
                                    <div class="as-label">Fecha cancelación:</div>
                                    <div class="as-value"><asp:Label ID="lblFechaCancelacion" runat="server"></asp:Label></div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Cancelada por:</div>
                                    <div class="as-value"><asp:Label ID="lblCanceladaPor" runat="server"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                        <div id="divHeaderControls" runat="server" class="as-buttons-area">
                            <asp:Button ID="btnEditHeader" runat="server" Text="Editar" OnClick="btnEditHeader_Click" />
                            <asp:Button ID="btnSaveHeader" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSaveHeader_Click" />
                            <asp:Button ID="btnCancelHeader" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelHeader_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageHeader" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <div class="as-data-content">
                    <asp:Panel ID="pnlDetail" runat="server" CssClass="as-data-area" DefaultButton="btnSaveDetail">
                        <asp:Panel ID="pnlBuscarProducto" runat="server" CssClass="as-field buscar-producto icon-button" DefaultButton="btnBuscarProducto">
                            <div class="as-label">Buscar Producto:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbProducto" runat="server"></asp:TextBox>
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnBuscarProducto" runat="server" Text="Buscar" OnClick="btnBuscarProducto_Click" />
                                </div>
                                <uc1:BuscarProducto runat="server" id="BuscarProducto" SoloInventario="true" OnSeleccionado="BuscarProducto_Seleccionado" />
                            </div>
                            <div class="as-input-notes">
                                Buscar por código o nombre
                            </div>
                        </asp:Panel>
                        <div class="as-field codigo">
                            <div class="as-label">Código:</div>
                            <div class="as-value">
                                <asp:HiddenField ID="hfldProductoID" runat="server" Value="-1" />
                                <asp:TextBox ID="txbProductoCodigo" runat="server" ReadOnly="true"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvProducto" runat="server" ControlToValidate="txbProductoCodigo" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Ingresa el número de parte" ValidationGroup="Detail" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field numerico">
                            <div class="as-label">Cantidad:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbCantidad" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCantidad" runat="server" ControlToValidate="txbCantidad" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Ingresa la cantidad" ValidationGroup="Detail" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revCantidad" runat="server" ControlToValidate="txbCantidad" Display="Dynamic" SetFocusOnError="True" 
                                    ErrorMessage="Valor inválido" ValidationGroup="Detail" CssClass="as-error-message"
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field unidad-medida">
                            <div class="as-label">UM:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlUnidadMedida" runat="server" DataValueField="ID" DataTextField="Abreviacion"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="as-field almacen">
                            <div class="as-label">Almacén:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlAlmacen" runat="server" DataTextField="Nombre" DataValueField="ID"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlAlmacen_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                        <div id="divLocalidad" runat="server" class="as-field localidad">
                            <div class="as-label">Localidad:</div>
                            <div class="as-value"><asp:DropDownList ID="ddlLocalidad" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList></div>
                        </div>
                        <div class="as-field importe">
                            <div class="as-label">Costo:</div>
                            <div class="as-value">
                                <asp:HiddenField ID="hfldMonedaID" runat="server" />
                                <asp:HiddenField ID="hfldTipoCambio" runat="server" />
                                <asp:TextBox ID="txbCosto" runat="server"></asp:TextBox>
                                <asp:Label ID="lblMonedaClave" runat="server"></asp:Label>
                                <asp:RegularExpressionValidator ID="revCosto" runat="server" 
                                    ControlToValidate="txbCosto" CssClass="as-error-message" Display="Dynamic" 
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Detail"
                                    SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field as-field-italic info-producto">
                            <asp:Label ID="lblProductoNombre" runat="server"></asp:Label>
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
                                <div class="as-grid-column nombre">Nombre</div>
                                <div class="as-grid-column numerico">Cantidad</div>
                                <div class="as-grid-column unidad-medida">UM</div>
                                <div class="as-grid-column almacen">Almacén</div>
                                <div class="as-grid-column localidad">Localidad</div>
                                <div class="as-grid-column importe">Costo</div>
                                <div class="as-grid-column as-buttons-area">&nbsp;</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column codigo">
                                        <div class="as-label">Código:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoCodigo" runat="server" Text='<%# Eval("Producto.Codigo") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column nombre">
                                        <div class="as-label">Nombre:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoNombre" runat="server" Text='<%# Eval("Producto.Nombre") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column numerico">
                                        <div class="as-label">Cantidad:</div>
                                        <div class="as-value"><asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("Cantidad", "{0:#,##0.####}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column unidad-medida">
                                        <div class="as-label">UM:</div>
                                        <div class="as-value"><asp:Label ID="lblProductoUM" runat="server" Text='<%# Eval("UnidadMedida.Abreviacion") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column almacen">
                                        <div class="as-label">Almacén:</div>
                                        <div class="as-value"><asp:Label ID="lblAlmacen" runat="server" Text='<%# Eval("Almacen.Nombre") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column localidad">
                                        <div class="as-label">Localidad:</div>
                                        <div class="as-value"><asp:Label ID="lblLocalidad" runat="server" Text='<%# Eval("Localidad.Codigo") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Costo:</div>
                                        <div class="as-value"><asp:Label ID="lblCosto" runat="server" Text='<%# Eval("Costo", "{0:#,###0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column as-buttons-area">
                                        <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" Visible='<%# !ReadOnly %>' />
                                    </div>
                                </div>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>