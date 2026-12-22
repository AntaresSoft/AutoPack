<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BarraProgresoControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.BarraProgresoControl" %>
<div class="control-barra-progreso">
    <asp:Repeater ID="repBarraProgreso" runat="server">
        <ItemTemplate>
            <div class="bar-etapa">
                <div class="bar-label"><asp:Label ID="lblName" runat="server" Text='<%# Eval("Label") %>'></asp:Label></div>
                <div class="bar-image"><img src='<%# GetImage(Eval("Type").ToString()) %>' /></div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
    <div class="as-buttons-area">
        <asp:Button ID="btnRegresar" runat="server" Text="Regresar" CssClass="as-btn-cancel" OnClick="btnRegresar_Click" />
        <asp:Button ID="btnAvanzar" runat="server" Text="Avanzar" CssClass="as-btn-save" OnClick="btnAvanzar_Click" />
    </div>
</div>