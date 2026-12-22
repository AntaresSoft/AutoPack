<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BuscarFactura.ascx.cs" Inherits="ASWebFramework.UserControls.BuscadoresControls.BuscarFactura" %>
<div class="control-buscador control-buscador-facturas">
    <div id="divBusqueda" runat="server" visible="false" class="busqueda">
        <div class="opciones-extra">
            <div class="btn-cerrar"><asp:LinkButton ID="lbtnCerrar" runat="server" OnClick="lbtnCerrar_Click">&times; Cerrar</asp:LinkButton></div>
        </div>
        <div class="scroll">
            <div id="divResultados" runat="server" visible="false">
                <div class="buscador-resultado">
                    <div class="resultado-columna resultado-folio">Folio</div>
                    <div class="resultado-columna resultado-importe">Total</div>
                    <div class="resultado-columna resultado-importe">Saldo</div>
                </div>
                <asp:Repeater ID="repResultados" runat="server" OnItemCommand="repResultados_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnSeleccionar" runat="server" CommandName="Seleccionar" ClientIDMode="AutoID">
                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                            <div class="buscador-resultado">
                                <div class="resultado-columna resultado-folio"><asp:Label ID="lblFolio" runat="server" Text='<%# Eval("SerieNumero") %>'></asp:Label></div>
                                <div class="resultado-columna resultado-importe"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.00##}") %>'></asp:Label></div>
                                <div class="resultado-columna resultado-importe"><asp:Label ID="lblSaldo" runat="server" Text='<%# (Convert.ToDouble(Eval("Saldo")) - Convert.ToDouble(Eval("PagoPendiente"))).ToString("#,##0.00##") %>'></asp:Label></div>
                            </div>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div id="divNoResultados" runat="server" visible="false" class="no-encontrado">
                No se encontró ninguna factura
            </div>
        </div>
    </div>
</div>