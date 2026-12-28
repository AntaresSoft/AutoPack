<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ContactoControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.ContactoControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarClienteInline.ascx" TagPrefix="uc1" TagName="BuscarClienteInline" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProveedorInline.ascx" TagPrefix="uc1" TagName="BuscarProveedorInline" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProveedorControl.ascx" TagPrefix="uc1" TagName="ProveedorControl" %>
<div class="control-contacto">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title">Contacto</div>
                    <div class="as-field">
                        <div class="as-label">Tipo:</div>
                        <div class="as-value">
                            <asp:Label ID="lblTipo" runat="server"></asp:Label>
                            <asp:RadioButtonList ID="rbtnlTipo" runat="server" RepeatDirection="Horizontal"
                                AutoPostBack="true" OnSelectedIndexChanged="rbtnlTipo_SelectedIndexChanged">
                                <asp:ListItem Text="Cliente"></asp:ListItem>
                                <asp:ListItem Text="Proveedor"></asp:ListItem>
                                <asp:ListItem Text="Otro"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="as-data-spacer"></div>
                    <div class="as-field contacto as-required">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbNombre" runat="server" MaxLength="255"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txbNombre" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El nombre del contacto es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field telefono">
                        <div class="as-label">Teléfono:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbTelefono" runat="server" MaxLength="20"></asp:TextBox>
                        </div>
                    </div>
                    <div class="as-field correo">
                        <div class="as-label">Correo:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbCorreo" runat="server" MaxLength="255"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txbCorreo" Display="Dynamic" SetFocusOnError="True" 
                                ErrorMessage="Dirección de correo inválida" CssClass="as-error-message" ValidationGroup="Data"
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="as-field nombre-empresa">
                        <div class="as-label">Empresa:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbEmpresa" runat="server" MaxLength="255"></asp:TextBox>
                            <uc1:BuscarClienteInline runat="server" ID="BuscarClienteInline" BotonAgregar="true"
                                OnClick="BuscarClienteInline_Click" OnSeleccionado="BuscarClienteInline_Seleccionado" OnNuevoCliente="BuscarClienteInline_NuevoCliente" />
                            <uc1:BuscarProveedorInline runat="server" id="BuscarProveedorInline" BotonAgregar="true"
                                OnClick="BuscarProveedorInline_Click" OnSeleccionado="BuscarProveedorInline_Seleccionado" OnNuevoProveedor="BuscarProveedorInline_NuevoProveedor" />
                        </div>
                    </div>
                    <div class="as-field contacto-departamento">
                        <div class="as-label">Departamento:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbDepartamento" runat="server" MaxLength="100"></asp:TextBox>
                        </div>
                    </div>
                    <div class="as-field contacto-puesto">
                        <div class="as-label">Puesto:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbPuesto" runat="server" MaxLength="100"></asp:TextBox>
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
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
<uc1:ClienteControl runat="server" ID="ClienteControl" OnSaved="ClienteControl_Saved" OnClosed="ClienteControl_Closed" />
<uc1:ProveedorControl runat="server" ID="ProveedorControl" OnSaved="ProveedorControl_Saved" OnClosed="ProveedorControl_Closed" />
