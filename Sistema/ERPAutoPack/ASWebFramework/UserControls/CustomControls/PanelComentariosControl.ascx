<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PanelComentariosControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.PanelComentariosControl" %>
<AntaresSoft:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" c />
<div class="control-panel-comentarios">
    <div id="divTitle" runat="server" class="as-content-section-title-bar">Comentarios</div>
    <asp:Panel ID="pnlComentarios" runat="server" CssClass="as-data-area" DefaultButton="btnSave">
        <div class="as-field add">
            <div class="as-buttons-area">
                <asp:Button ID="btnAdd" runat="server" Text="Agregar comentario" OnClick="btnAdd_Click" />
            </div>
        </div>
        <div id="divAdd" runat="server" visible="false" class="as-field comentario">
            <div class="as-value">
                <asp:TextBox ID="txbComentario" runat="server"></asp:TextBox>
                <asp:TextBox ID="txbComentarioMultiline" runat="server" TextMode="MultiLine" Visible="false"></asp:TextBox>
            </div>
            <div class="as-input-notes">Agrega un nuevo comentario</div>
            <div class="as-buttons-area">
                <asp:Button ID="btnSave" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
            </div>
        </div>
        <div class="as-error-message">
            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
        </div>
    </asp:Panel>
    <div class="as-data-content">
        <asp:Repeater ID="repComentarios" runat="server" OnItemCommand="repComentarios_ItemCommand">
            <ItemTemplate>
                <div class="comentario-row">
                    <asp:Label ID="lblFecha" runat="server" Visible="<%# ShowDate %>" CssClass="fecha"
                        Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) + " - " %>'></asp:Label>
                    <asp:Label ID="lblComentario" runat="server" Text='<%# ASWebFramework.Helper.FixTextoSaltoLinea(Eval("ComentarioText").ToString()) %>' 
                        Visible='<%# !Convert.ToBoolean(Eval("Link")) %>'></asp:Label>
                    <asp:HyperLink ID="lnkComentarioLink" runat="server" Text='<%# Eval("ComentarioText") %>' NavigateUrl='<%# Eval("ComentarioText") %>'
                        Visible='<%# Convert.ToBoolean(Eval("Link")) %>'></asp:HyperLink>
                    <div class="as-buttons-area">
                        <asp:ImageButton ID="ibtnDelete" runat="server" ImageUrl="~/resources/images/cancel-icon.png" ToolTip="Borrar"
                            CommandArgument='<%# Eval("ID") %>' CommandName="Delete" CssClass="link" />
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>