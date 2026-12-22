<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BuscarProveedor.ascx.cs" Inherits="ASWebFramework.UserControls.BuscadoresControls.BuscarProveedor" %>
<div class="control-buscador control-buscador-proveedores">
    <div id="divBusqueda" runat="server" visible="false" class="busqueda">
        <div class="opciones-extra">
            <asp:LinkButton ID="lbtnNuevoProveedor" runat="server" Text="Nuevo Proveedor" OnClick="lbtnNuevoProveedor_Click"></asp:LinkButton>
            <div class="btn-cerrar"><asp:LinkButton ID="lbtnCerrarBottom" runat="server" OnClick="lbtnCerrar_Click">&times; Cerrar</asp:LinkButton></div>
        </div>
        <div class="as-scroll-panel">
            <div id="divResultados" runat="server" visible="false">
                <asp:Repeater ID="repResultados" runat="server" OnItemCommand="repResultados_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnSeleccionar" runat="server" CommandName="Seleccionar" ClientIDMode="AutoID">
                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                            <div class="buscador-resultado">
                                <div class="resultado-columna resultado-numero"><asp:Label ID="lblNumero" runat="server" Text='<%# Eval("Numero") %>'></asp:Label></div>
                                <div class="resultado-columna resultado-nombre"><asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label></div>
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