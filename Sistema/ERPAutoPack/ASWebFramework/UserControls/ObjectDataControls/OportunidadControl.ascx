<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="OportunidadControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.OportunidadControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarCliente.ascx" TagPrefix="uc1" TagName="BuscarCliente" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<%@ Register Src="~/UserControls/CustomControls/BarraProgresoControl.ascx" TagPrefix="uc1" TagName="BarraProgresoControl" %>
<%@ Register Src="~/UserControls/CustomControls/AdjuntarArchivosControl.ascx" TagPrefix="uc1" TagName="AdjuntarArchivosControl" %>
<%@ Register Src="~/UserControls/CustomControls/PanelComentariosControl.ascx" TagPrefix="uc1" TagName="PanelComentariosControl" %>
<div class="control-oportunidad">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <uc1:ClienteControl runat="server" ID="ClienteControl" OnCanceled="ClienteControl_Canceled" OnSaved="ClienteControl_Saved" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title">Oportunidad</div>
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
                                OnNoEncontrado="BuscarCliente_NoEncontrado"
                                OnCerrado="BuscarCliente_Cerrado"/>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnCancelCrear" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageBuscar" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCrear" runat="server" CssClass="as-data-section" DefaultButton="btnSave">
                        <div id="divNumero" runat="server" class="as-field numero-control">
                            <div class="as-value"># <asp:Label ID="lblNumero" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-container-panel-horizontal">
                            <div class="as-field tipo-proyecto as-required">
                                <div class="as-label">Tipo de Proyecto:</div>
                                <div class="as-value">
                                    <asp:RadioButtonList ID="rbtnlTipoProyecto" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="Maquinado" Value="Q" />
                                        <asp:ListItem Text="MRO" Value="M" />
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="rfvTipoProyecto" runat="server" ControlToValidate="rbtnlTipoProyecto" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Seleccione el tipo de proyecto" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <AntaresSoft:ASTabs runat="server" ID="ASTabs" OnSelected="ASTabs_Selected" />
                        <div id="divGeneral" runat="server">
                            <div class="as-container-panel-horizontal">
                                <div class="as-field cliente">
                                    <div class="as-label">Cliente:</div>
                                    <div class="as-value"><asp:Label ID="lblCliente" runat="server"></asp:Label></div>
                                </div>
                            </div>
                            <div class="as-container-panel-horizontal">
                                <div class="as-field planta as-required">
                                    <div class="as-label">Planta:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbPlanta" runat="server" MaxLength="100"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvPlanta" runat="server" ControlToValidate="txbPlanta" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="La planta es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="as-field date as-required">
                                    <div class="as-label">Fecha Creación:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbFechaCreacion" runat="server" TextMode="Date"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvFechaCreacion" runat="server" ControlToValidate="txbFechaCreacion" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="La fecha de creación es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="as-container-panel-horizontal">
                                <div class="as-field proyecto as-required">
                                    <div class="as-label">Nombre del Proyecto:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbProyecto" runat="server" MaxLength="255"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvProyecto" runat="server" ControlToValidate="txbProyecto" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="El nombre del proyecto es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="as-field date">
                                    <div class="as-label">Fecha Conclusión:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbFechaConclusion" runat="server" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="as-container-panel-horizontal">
                                <div class="as-field importe">
                                    <div class="as-label">Monto Oportunidad:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbMonto" runat="server"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revMonto" runat="server" 
                                            ControlToValidate="txbMonto" CssClass="as-error-message" Display="Dynamic" 
                                            ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                            SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="as-field moneda as-required">
                                    <div class="as-label">Moneda:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True" InitialValue="-1"
                                            ErrorMessage="Selecciona la moneda" CssClass="as-error-message" ValidationGroup="Data"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="as-field prioridad">
                                <div class="as-label">Prioridad:</div>
                                <div class="as-value">
                                    <asp:RadioButtonList ID="rbtnlPrioridad" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="Baja" Value="1" />
                                        <asp:ListItem Text="Media" Value="2" />
                                        <asp:ListItem Text="Alta" Value="3" />
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <div class="as-data-spacer"></div>
                            <div class="as-field responsables">
                                <div class="as-label">Vendedor Responsable:</div>
                                <div class="as-value">
                                    <asp:CheckBoxList ID="chbVendedores" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:CheckBoxList>
                                </div>
                            </div>
                        </div>
                        <div id="divEstatus" runat="server" visible="false" class="seccion-estatus">
                            <div class="as-field estatus-label">
                                <div class="as-label">Estatus:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblEstatus" runat="server"></asp:Label>
                                    <div class="as-buttons-area">
                                        <asp:Button ID="btnTerminarOportunidad" runat="server" Text="Concluir Oportunidad" OnClick="btnTerminarOportunidad_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="as-data-space"></div>
                            <div id="divAvance" runat="server" class="as-field estatus">
                                <div class="as-label">Avance:</div>
                                <div class="as-value">
                                    <uc1:BarraProgresoControl runat="server" ID="bprgAvance" OnAvanzar="bprgAvance_Avanzar" />
                                </div>
                            </div>
                            <div id="divOportunidad" runat="server" class="as-field estatus">
                                <div class="as-label">Oportunidad:</div>
                                <div class="as-value">
                                    <uc1:BarraProgresoControl runat="server" ID="bprgOportunidad" OnAvanzar="bprgOportunidad_Avanzar" />
                                </div>
                            </div>
                        </div>
                        <div id="divArchivos" runat="server" visible="false" class="archivos">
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
                        <div id="divComentarios" runat="server" visible="false" class="comentarios">
                            <div class="as-container-panel-horizontal">
                                <div class="as-field comentario">
                                    <div class="as-label">Agregar comentario:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbComentario" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <div class="as-buttons-area">
                                        <asp:Button ID="btnAgregarComentario" runat="server" Text="Agregar" OnClick="btnAgregarComentario_Click" />
                                    </div>
                                </div>
                            </div>
                            <uc1:PanelComentariosControl runat="server" ID="PanelComentariosControl" ShowTitleBar="false" ShowPanel="false"
                                OnClick="PanelComentariosControl_Click" />
                        </div>
                        <div class="as-buttons-area">
                            <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                            <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                            <asp:Button ID="btnCambiarCliente" runat="server" Text="Seleccionar otro cliente" OnClick="btnCambiarCliente_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <asp:Button ID="btnCancelarOportunidad" runat="server" Text="Cancelar oportunidad" CssClass="as-btn-delete" OnClick="btnCancelarOportunidad_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                </asp:Panel>
            </div>
            <uc1:AdjuntarArchivosControl runat="server" ID="AdjuntarArchivosControl"
                OnArchivoAdjuntado="AdjuntarArchivosControl_ArchivoAdjuntado" OnMessageReturned="AdjuntarArchivosControl_MessageReturned" OnCerrado="AdjuntarArchivosControl_Cerrado" />
        </ContentTemplate>
    </asp:UpdatePanel>
</div>