<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ASFiltroFechas.ascx.cs" Inherits="ASWebFramework.UserControls.ASUserControls.ASFiltroFechas" %>
<asp:Calendar ID="hfldFechaI" runat="server" Visible="false"></asp:Calendar>
<asp:Calendar ID="hfldFechaF" runat="server" Visible="false"></asp:Calendar>
<asp:HiddenField ID="hfldEnableDia" runat="server" Value="1" />
<div class="as-control-filtrofechas">
    <div id="divSelMes" runat="server" class="seleccionar-mes">
        <div class="filtrofechas-panel panel-mes">
            <div class="filtrofechas-item item-icon"><asp:ImageButton ID="ibtnAntMes" runat="server" ToolTip="Mes anterior" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/prev-med.png" OnClick="ibtnAntMes_Click" /></div>
            <div class="filtrofechas-item"><span class="mes"><asp:Label ID="lblMes" runat="server"></asp:Label></span></div>
            <div class="filtrofechas-item item-icon"><asp:ImageButton ID="ibtnSigMes" runat="server" ToolTip="Mes siguiente" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/next-med.png" OnClick="ibtnSigMes_Click" /></div>
        </div>
        <div class="filtrofechas-panel panel-año">
            <asp:ImageButton ID="ibtnAntAno" runat="server" ToolTip="Año anterior" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/prev-small.png" OnClick="ibtnAntAno_Click" />
            <span class="año"><asp:Label ID="lblAno" runat="server"></asp:Label></span>
            <asp:ImageButton ID="ibtnSigAno" runat="server" ToolTip="Año anterior" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/next-small.png" OnClick="ibtnSigAno_Click" />
        </div>
        <div id="divButtonsPanel1" runat="server" class="filtrofechas-panel as-buttons-area">
            <asp:ImageButton ID="ibtnMesAbrirCalendario" runat="server" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/calendar-small.png" CssClass="calendario-icon" OnClick="ibtnMesAbrirCalendario_Click" /> | 
            <asp:LinkButton ID="lbtnDia" runat="server" Text="Día" OnClick="lbtnDia_Click" ></asp:LinkButton>
            <asp:Label ID="lblSeparadorMesDiaMes" runat="server" Text=" | "></asp:Label>
            <asp:LinkButton ID="lbtnMes" runat="server" Text="Mes" OnClick="lbtnPorMes_Click" ></asp:LinkButton>
            <asp:Label ID="lblSeparadorMesMesAño" runat="server" Text=" | "></asp:Label>
            <asp:LinkButton ID="lbtnAño" runat="server" Text="Año" OnClick="lbtnAño_Click" ></asp:LinkButton>
            <asp:Label ID="lblSeparadorMesAñoRango" runat="server" Text=" | "></asp:Label>
            <asp:LinkButton ID="lbtnRangoFechas" runat="server" Text="Rango de Fechas" OnClick="lbtnRangoFechas_Click" ></asp:LinkButton>
            <div class="calendario" runat="server" id="divCalMesFecha" visible="false">
                <asp:Calendar ID="calMesFecha" runat="server" OnSelectionChanged="calMesFecha_SelectionChanged"></asp:Calendar>
            </div>
        </div>
    </div>
    <div id="divAño" runat="server" visible="false" class="seleccionar-año">
        <div class="filtrofechas-panel panel-año">
            <asp:ImageButton ID="ibtnAntAno2" runat="server" ToolTip="Año anterior" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/prev-med.png" OnClick="ibtnAntAno_Click" />
            <span class="mes"><asp:Label ID="lblAño" runat="server"></asp:Label></span>
            <asp:ImageButton ID="ibtnSigAno2" runat="server" ToolTip="Año anterior" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/next-med.png" OnClick="ibtnSigAno_Click" />
        </div>
        <div id="divButtonsPanel2" runat="server" class="filtrofechas-panel as-buttons-area">
            <asp:LinkButton ID="lbtnDia2" runat="server" Text="Día" OnClick="lbtnDia_Click" ></asp:LinkButton>
            <asp:Label ID="lblSeparadorAñoDiaMes" runat="server" Text=" | "></asp:Label>
            <asp:LinkButton ID="lbtnPorMes2" runat="server" Text="Mes" OnClick="lbtnPorMes_Click" ></asp:LinkButton>
            <asp:Label ID="lblSeparadorAñoMesRango" runat="server" Text=" | "></asp:Label>
            <asp:LinkButton ID="lbtnRangoFechas2" runat="server" Text="Rango de Fechas" OnClick="lbtnRangoFechas_Click" ></asp:LinkButton>
        </div>
    </div>
    <div id="divSelFechas" runat="server" visible="false" class="seleccionar-fechas">
        <div class="filtrofechas-panel panel-rango">
            <div class="seleccionar-fecha">
                <span class="titulo">Desde:</span><br />
                <asp:Label ID="lblFechaI" runat="server"></asp:Label>
                <asp:ImageButton ID="ibtnFechaI" runat="server" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/calendar-small.png" OnClick="ibtnFechaI_Click" />
                <div class="calendario" runat="server" id="divCalFechaI" visible="false">
                    <asp:Calendar ID="calFechaI" runat="server" OnSelectionChanged="calFechaI_SelectionChanged"></asp:Calendar>
                </div>
            </div>
            <div class="seleccionar-fecha">
                -
            </div>
            <div class="seleccionar-fecha">
                <span class="titulo">Hasta:</span><br />
                <asp:Label ID="lblFechaF" runat="server"></asp:Label>
                <asp:ImageButton ID="ibtnFechaF" runat="server" ImageUrl="~/resources/images/as_usercontrols_images/as-filtrofechas/calendar-small.png" OnClick="ibtnFechaF_Click" />
                <div class="calendario" runat="server" id="divCalFechaF" visible="false">
                    <asp:Calendar ID="calFechaF" runat="server" OnSelectionChanged="calFechaF_SelectionChanged"></asp:Calendar>
                </div>
            </div>
        </div>
        <div id="divButtonsPanel3" runat="server" class="filtrofechas-panel as-buttons-area">
            <span class="as-buttons-area"><asp:LinkButton ID="lbtnBuscar" runat="server" Text="Mostrar" OnClick ="lbtnBuscar_Click"></asp:LinkButton></span>
            <asp:Label ID="lblSeparadorRangoBuscarDia" runat="server" Text=" | "></asp:Label>
            <span class="as-buttons-area"><asp:LinkButton ID="lbtnDia3" runat="server" Text="Día" OnClick="lbtnDia_Click" ></asp:LinkButton></span>
            <asp:Label ID="lblSeparadorRangoDiaMes" runat="server" Text=" | "></asp:Label>
            <span class="as-buttons-area"><asp:LinkButton ID="lbtnPorMes" runat="server" Text="Mes" OnClick="lbtnPorMes_Click"></asp:LinkButton></span>
            <asp:Label ID="lblSeparadorRangoMesAño" runat="server" Text=" | "></asp:Label>
            <span class="as-buttons-area"><asp:LinkButton ID="lbtnAño2" runat="server" Text="Año" OnClick="lbtnAño_Click" ></asp:LinkButton></span>
        </div>
    </div>
</div>