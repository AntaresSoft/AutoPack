<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BuscarUnidadMedidaSAT.ascx.cs" Inherits="ASWebFramework.UserControls.BuscadoresControls.BuscarUnidadMedidaSAT" %>
<div class="control-buscador control-buscador-claveunidad">
    <div id="divBusqueda" runat="server" visible="false" class="busqueda">
        <asp:Panel ID="pnlBuscar" runat="server" DefaultButton="btnBuscar" CssClass="buscador-panel">
            <asp:TextBox ID="txbBuscar" runat="server"></asp:TextBox>
            <div class="as-buttons-area">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                <asp:Button ID="btnTodos" runat="server" Text="Todos" OnClick="btnTodos_Click" />
            </div>
        </asp:Panel>
        <div class="opciones-extra">
            <div class="btn-cerrar"><asp:LinkButton ID="lbtnCerrar" runat="server" OnClick="lbtnCerrar_Click">&times; Cerrar</asp:LinkButton></div>
        </div>
        <div class="as-scroll-panel">
            <div id="divResultados" runat="server" visible="false">
                <asp:Repeater ID="repResultados" runat="server" OnItemCommand="repResultados_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnSeleccionar" runat="server" CommandName="Seleccionar" ClientIDMode="AutoID">
                            <asp:HiddenField ID="hfldClave" runat="server" Value='<%# Eval("Clave") %>' />
                            <div class="buscador-resultado">
                                <div class="resultado-columna resultado-clave"><asp:Label ID="lblClave" runat="server" Text='<%# Eval("Clave") %>'></asp:Label></div>
                                <div class="resultado-columna resultado-descripcion"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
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