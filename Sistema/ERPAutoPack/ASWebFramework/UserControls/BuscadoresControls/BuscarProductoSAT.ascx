<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BuscarProductoSAT.ascx.cs" Inherits="ASWebFramework.UserControls.BuscadoresControls.BuscarProductoSAT" %>
<div class="control-buscador control-buscador-productos-sat">
    <div id="divBusqueda" runat="server" visible="false" class="busqueda">
        <div class="top-opciones">
            <div class="btn-cerrar"><asp:LinkButton ID="lbtnCerrarTop" runat="server" OnClick="lbtnCerrar_Click">&times; Cerrar</asp:LinkButton></div>
        </div>
        <asp:Panel ID="pnlBuscar" runat="server" DefaultButton="btnBuscar" CssClass="buscador-panel">
            <asp:TextBox ID="txbBuscar" runat="server"></asp:TextBox>
            <div class="as-buttons-area">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                <asp:Button ID="btnTodos" runat="server" Text="Todos" OnClick="btnTodos_Click" />
            </div>
        </asp:Panel>
        <div class="opciones-extra">
            <asp:LinkButton ID="lbtnBuscarCatalogo" runat="server" Text="Buscar en catálogo del SAT" OnClick="lbtnBuscarCatalogo_Click"></asp:LinkButton>
            <asp:LinkButton ID="lbtnMostrarAgregados" runat="server" Text="Mostrar agregados" OnClick="lbtnMostrarAgregados_Click"></asp:LinkButton>
            <div class="btn-cerrar"><asp:LinkButton ID="lbtnCerrarBottom" runat="server" OnClick="lbtnCerrar_Click">&times; Cerrar</asp:LinkButton></div>
        </div>
        <div id="divAgregarCatalogoSAT" runat="server" visible="false">
            <div class="buscador-seccion">Catálogo Productos/Servicios SAT</div>
            <div class="buscador-opciones">
                <div>Seleccione el tipo de producto/servicio:</div>
                <asp:DropDownList ID="ddlTipo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTipo_SelectedIndexChanged"
                    DataTextField="Key" DataValueField="Value">
                </asp:DropDownList>
            </div>
            <div id="divDivision" runat="server" visible="false" class="buscador-opciones">
                <div>División:</div>
                <asp:DropDownList ID="ddlDivision" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDivision_SelectedIndexChanged"
                    DataTextField="Key" DataValueField="Value">
                </asp:DropDownList>
            </div>
            <div id="divClase" runat="server" visible="false" class="buscador-opciones">
                <div>Clase:</div>
                <asp:DropDownList ID="ddlClase" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlClase_SelectedIndexChanged"
                    DataTextField="Key" DataValueField="Value">
                </asp:DropDownList>
            </div>
            <asp:Panel ID="pnlBuscarSAT" runat="server" DefaultButton="btnBuscarSAT" CssClass="area-input buscador-opciones">
                <div>Buscar por palabras o clave del producto/servicio:</div>
                <div class="campo-buscar"><asp:TextBox ID="txbBuscarSAT" runat="server"></asp:TextBox></div>
                <div class="as-buttons-area">
                    <asp:Button ID="btnBuscarSAT" runat="server" Text="Buscar" OnClick="btnBuscarSAT_Click" />
                    <asp:Label ID="lblErrorMessage" runat="server" CssClass="as-error-message"></asp:Label>
                </div>
            </asp:Panel>
        </div>
        <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" Visible="false" OnPageChanged="ASPageControl_PageChanged" />
        <div class="as-scroll-panel">
            <div id="divCatalogoSAT" runat="server" visible="false">
                <asp:Repeater ID="repClaveProdServBuscar" runat="server" OnItemCommand="repClaveProdServBuscar_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnSeleccionar" runat="server" CommandName="Seleccionar" ClientIDMode="AutoID">
                            <asp:HiddenField ID="hfldClaveProdServClave" runat="server" Value='<%# Eval("Clave") %>' />
                            <div class="buscador-resultado">
                                <div class="resultado-columna resultado-codigo"><asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("Clave") %>'></asp:Label></div>
                                <div class="resultado-columna resultado-nombre"><asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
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