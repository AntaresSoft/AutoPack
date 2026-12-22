<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TerminosCondicionesControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.TerminosCondicionesControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<div class="control-terminos-condiciones">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Términos y condiciones</div>
                    <div class="as-field termino-condicion as-required">
                        <div class="as-label">Descripción:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbTerminoCondicionDescripcion" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTerminoCondicionDescripcion" runat="server" ControlToValidate="txbTerminoCondicionDescripcion" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Ingresa el término o condición" CssClass="as-error-message" ValidationGroup="Data"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field">
                        <div class="as-buttons-area">
                            <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                            <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        </div>
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
                        <asp:Button ID="btnClose" runat="server" Text="Cerrar" CssClass="as-btn-cancel" OnClick="btnClose_Click" />
                    </div>
                    <div class="as-data-spacer"></div>
                    <div class="as-scroll-panel">
                        <asp:DataList ID="dlstTerminosCondiciones" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstTerminosCondiciones_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column termino-condicion">Descripción</div>
                                    <div class="as-grid-column as-buttons-area">&nbsp;</div>
                                    <div class="as-grid-column sort">&nbsp;</div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                    <div class="as-grid-row">
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                        <div class="as-grid-column termino-condicion">
                                            <div class="as-label">Descripción:</div>
                                            <div class="as-value"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column as-buttons-area">
                                            <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" />
                                        </div>
                                        <div class="as-grid-column sort">
                                            <asp:ImageButton ID="ibtnSubir" runat="server" ImageUrl="~/resources/images/move_up.png" AlternateText="Subir" CommandName="Subir" />
                                            <asp:ImageButton ID="ibtnBajar" runat="server" ImageUrl="~/resources/images/move_down.png" AlternateText="Bajar" CommandName="Bajar" />
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>