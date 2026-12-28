<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BuscarProveedorContacto.ascx.cs" Inherits="ASWebFramework.UserControls.BuscadoresControls.BuscarProveedorContacto" %>
<div class="control-buscador control-buscador-proveedor-contactos">
    <div class="buscador-panel-seleccionado icon-button">
        <div class="buscador-panel-seleccionado-item buscador-panel-seleccionado-textbox">
            <asp:DropDownList ID="ddlContactos" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList>
        </div>
        <div class="buscador-panel-seleccionado-item buscador-panel-seleccionado-controles">
            <asp:ImageButton ID="ibtnAbrirBusqueda" runat="server" ImageUrl="~/resources/images/search-icon.png" ToolTip="Buscar"
                OnClick="ibtnAbrirBusqueda_Click"/>
            <asp:ImageButton ID="ibtnAgregar" runat="server" ImageUrl="~/resources/images/add-icon.png" ToolTip="Agregar"
                OnClick="ibtnAgregar_Click"/>
        </div>
    </div>
    <div id="divBusqueda" runat="server" visible="false" class="busqueda">
        <asp:Panel ID="pnlBuscar" runat="server" DefaultButton="btnBuscar" CssClass="area-input buscador-opciones">
            <div class="campo-buscar">
                <asp:TextBox ID="txbBuscar" runat="server"></asp:TextBox>
            </div>
            <div class="as-buttons-area">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                <asp:Button ID="btnCancelarBusqueda" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
            </div>
        </asp:Panel>
        <div id="divPanelResultados" runat="server" visible="false" class="as-scroll-panel">
            <div id="divResultados" runat="server" visible="false">
                <asp:Repeater ID="repResultados" runat="server" OnItemCommand="repResultados_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnSeleccionar" runat="server" CommandName="Seleccionar" ClientIDMode="AutoID">
                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                            <div class="buscador-resultado">
                                <div class="resultado-columna resultado-contacto"><asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label></div>
                            </div>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div id="divNoResultados" runat="server" visible="false" class="no-encontrado">
                No se encontró ningún resultado
            </div>
        </div>
    </div>
</div>