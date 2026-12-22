<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="almacenes.aspx.cs" Inherits="ASWebFramework.catalogos.almacenes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/almacenes.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Almacenes
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="page-almacenes">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlAlmacen" runat="server" DefaultButton="btnSaveAlmacen" Visible="false" CssClass="as-data-area">
                    <div class="as-title">Almacén</div>
                    <div class="as-field nombre as-required">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbNombre" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txbNombre" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El nombre es requerido" ValidationGroup="Almacen" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field select">
                        <div class="as-label"></div>
                        <div class="as-value"><asp:CheckBox ID="chbEstructurado" runat="server" Text="Almacén estructurado" /></div>
                    </div>
                    <div class="as-field select">
                        <div class="as-label">Tipo Salidas:</div>
                        <div class="as-value">
                            <asp:RadioButtonList ID="rbtlFifo" runat="server">
                                <asp:ListItem Text="PEPS" Value="1"></asp:ListItem>
                                <asp:ListItem Text="UEPS" Value="0"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="as-field estatus">
                        <div class="as-label">Default Entrada</div>
                        <div class="as-value"><asp:Image ID="imgDefaultEntrada" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" /></div>
                    </div>
                    <div class="as-field estatus">
                        <div class="as-label">Default Salida</div>
                        <div class="as-value"><asp:Image ID="imgDefaultSalida" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" /></div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSaveAlmacen" runat="server" Text="Guardar" ValidationGroup="Almacen" CssClass="as-btn-save" OnClick="btnSaveAlmacen_Click" />
                        <asp:Button ID="btnCancelAlmacen" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <asp:Button ID="btnDeleteAlmacen" runat="server" Text="Borrar" Visible="false" CssClass="as-btn-delete" OnClick="btnDeleteAlmacen_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageAlmacen" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div id="divDefault" runat="server" visible="false" class="as-buttons-area">
                        <asp:Button ID="btnAlmacenDefaultEntrada" runat="server" Text="Default Entrada" OnClick="btnAlmacenDefaultEntrada_Click" />
                        <asp:Button ID="btnAlmacenDefaultSalida" runat="server" Text="Default Salida" OnClick="btnAlmacenDefaultSalida_Click" />
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlLocalidad" runat="server" DefaultButton="btnSaveLocalidad" Visible="false" CssClass="as-data-area">
                    <div class="as-title">Localidad</div>
                    <div class="as-field nombre as-required">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbNombreLocalidad" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNombreLocalidad" runat="server" ControlToValidate="txbNombreLocalidad" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El nombre es requerido" ValidationGroup="Localidad" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field codigo">
                        <div class="as-label">Código:</div>
                        <div class="as-value"><asp:TextBox ID="txbCodigoLocalidad" runat="server" MaxLength="50"></asp:TextBox></div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSaveLocalidad" runat="server" Text="Guardar" ValidationGroup="Localidad" CssClass="as-btn-save" OnClick="btnSaveLocalidad_Click" />
                        <asp:Button ID="btnCancelLocalidad" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <asp:Button ID="btnDeleteLocalidad" runat="server" Text="Borrar" Visible="false" CssClass="as-btn-delete" OnClick="btnDeleteLocalidad_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageLocalidad" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnAgregarAlmacen" runat="server" Text="Agregar almacén" OnClick="btnAgregarAlmacen_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-almacenes">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <AntaresSoft:ASTabs ID="Tabs" runat="server" OnSelected="Tabs_Selected" />
                <div id="divAlmacenes" runat="server">
                    <div class="as-data-content">
                        <asp:DataList ID="dlstAlmacenes" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstAlmacenes_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column nombre">Nombre</div>
                                    <div class="as-grid-column estatus">Estructurado</div>
                                    <div class="as-grid-column estatus">Tipo<br />Salidas</div>
                                    <div class="as-grid-column estatus">Default<br />Entrada</div>
                                    <div class="as-grid-column estatus">Default<br />Salida</div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                    <div class="as-grid-row">
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                        <div class="as-grid-column nombre">
                                            <div class="as-label">Nombre:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label">Estructurado:</div>
                                            <div class="as-value">
                                                <asp:Image ID="imgEstructurado" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" Visible='<%# Eval("Estructurado") %>' />
                                            </div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label">Tipo Salidas:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblTipoSalidas" runat="server" Text='<%# Convert.ToBoolean(Eval("FIFO")) ? "PEPS" : "UEPS" %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label">Default Entrada:</div>
                                            <div class="as-value">
                                                <asp:Image ID="imgDefaultEntrada" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" Visible='<%# Eval("DefaultEntrada") %>' />
                                            </div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label">Default Salida:</div>
                                            <div class="as-value">
                                                <asp:Image ID="imgDefaultSalida" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" Visible='<%# Eval("DefaultSalida") %>' />
                                            </div>
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                </div>
                <div id="divLocalidades" runat="server" visible="false">
                    <div class="as-actions-panel">
                        <div class="as-data-area">
                            <div class="as-field">
                                <div class="as-label">Almacén:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlAlmacenes" runat="server" DataTextField="Nombre" DataValueField="ID"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlAlmacenes_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="as-field">
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnAgregarLocalidad" runat="server" Text="Agregar localidad" OnClick="btnAgregarLocalidad_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="as-data-content">
                        <asp:DataList ID="dlstLocalidades" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstLocalidades_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column nombre">Nombre</div>
                                    <div class="as-grid-column codigo">Código</div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                    <div class="as-grid-row">
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                        <div class="as-grid-column nombre">
                                            <div class="as-label">Nombre:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column codigo">
                                            <div class="as-label">Código:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("Codigo") %>'></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                </div>
                <asp:Panel ID="pnlConfiguracion" runat="server" DefaultButton="btnSaveConfiguracion" Visible="false" CssClass="as-data-area">
                    <div class="as-data-spacer"></div>
                    <div class="as-title">Almacenes Definidos:</div>
                    <div class="as-data-spacer"></div>
                    <div class="as-field">
                        <div class="as-label">Principal:</div>
                        <div class="as-value"><asp:DropDownList ID="ddlAlmacenPrincipal" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList></div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnSaveConfiguracion" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSaveConfiguracion_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageConfiguracion" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>