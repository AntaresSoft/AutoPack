/*
 * AntaresSoft Web Framework JaveScript Library
 * v1.0.1
 * https://antaressoft.com
 * 
 * Created date:    2022-09-02
 * Last change:     2022-10-05
 */

var userMenuOpen = false;
var activePanel = "";
var menuActive = false;
var filtrosAbiertos = 0;
var abrirFiltrosOnLoad;

window.onload = function () {
    if (typeof onLoad !== "undefined")
        onLoad();
    if (window.matchMedia("(max-width: 700px)").matches) {
        document.getElementById("Header").style.marginTop = "0";
        //document.getElementById("logo").style.display = "none";
    }
    else {
        document.getElementById("Header").style.marginTop = "0";
        document.getElementById("logo2").style.display = "none";
    }

    setDatePickers();

    if (abrirFiltrosOnLoad != null)
        abrirFiltros(abrirFiltrosOnLoad);
}
window.onresize = function () {
    scrollFunction();
    if (window.matchMedia("(max-width: 700px)").matches) {
        document.getElementById("LeftBar").removeAttribute("style");
        document.getElementById("Content").removeAttribute("style");
        document.getElementById("TopMenuHide").removeAttribute("style");
        hideMenu();
    }
    else {
        document.getElementById("LeftBar").style.width = "212px";
        document.getElementById("Header").style.marginLeft = "0";
    }
}
window.onscroll = function () {
    scrollFunction();
}

function scrollFunction() {
    if (window.matchMedia("(max-width: 700px)").matches) {
        if (document.body.scrollTop > 100 || document.documentElement.scrollTop > 100) {
            document.getElementById("Header").style.marginTop = "-60px";
            document.getElementById("logo2").style.display = "block";
        }
        else {
            document.getElementById("Header").style.marginTop = "0";
            document.getElementById("logo2").style.display = "block";
        }
    }
    else {
        document.getElementById("Header").style.marginTop = "0";
        document.getElementById("logo2").style.display = "none";
    }

    var elements = document.getElementsByClassName('as-grid-sticky-header');
    var sticky = elements[0];
    if (sticky != null) {
        if (document.body.scrollTop > 200) {
            sticky.style.position = "fixed";
            sticky.style.top = "120px";
        }
        else {
            sticky.style.position = "static";
            sticky.style.top = "auto";
        }
    }
}

function showHideUserMenu() {
    if (userMenuOpen)
        hideUserMenu();
    else
        showUserMenu();

    userMenuOpen = !userMenuOpen;
}
function showUserMenu() {
    document.getElementById("UserMenu").style.maxHeight = "500px";
    document.getElementById("btnUsrMnLn1").setAttribute("d", "M0,8 5,3");
    document.getElementById("btnUsrMnLn2").setAttribute("d", "M5,3 10,8");
}
function hideUserMenu() {
    document.getElementById("UserMenu").style.maxHeight = "0";
    document.getElementById("btnUsrMnLn1").setAttribute("d", "M0,3 5,8");
    document.getElementById("btnUsrMnLn2").setAttribute("d", "M5,8 10,3");
}

function closeMenu() {
    if (!window.matchMedia("(max-width: 700px)").matches) {
        document.getElementById("LeftBar").style.marginLeft = "-221px";
        document.getElementById("Content").style.marginLeft = "0px";
        document.getElementById("TopMenuHide").style.display = "block";
    }
}
function openMenu() {
    document.getElementById("LeftBar").removeAttribute("style");
    document.getElementById("Content").removeAttribute("style");
    document.getElementById("TopMenuHide").removeAttribute("style");
}

function showHideMenu() {
    if (menuActive) hideMenu();
    else showMenu();
}
function hideMenu() {
    document.getElementById("LeftBar").style.width = "0";
    document.getElementById("Header").style.marginLeft = "0";
    document.getElementById("LabelMenu").innerText = "MENU";
    document.getElementById("MenuBtnLn1").setAttribute("d", "M0,5 30,5");
    document.getElementById("MenuBtnLn2").setAttribute("d", "M0,14 30,14");
    document.getElementById("MenuBtnLn3").setAttribute("visibility", "visible");
    menuActive = false;
}
function showMenu() {
    document.getElementById("LeftBar").style.width = "80%";
    document.getElementById("Header").style.marginLeft = "80%";
    document.getElementById("LabelMenu").innerText = "CLOSE";
    document.getElementById("MenuBtnLn1").setAttribute("d", "M0,5 30,23");
    document.getElementById("MenuBtnLn2").setAttribute("d", "M30,5 0,23");
    document.getElementById("MenuBtnLn3").setAttribute("visibility", "hidden");
    menuActive = true;
}

function openClosePanelAcciones(tamano) {
    if (activePanel == "1")
        closePanelAcciones();
    else
        openPanelAcciones(tamano);
}
function openPanelAcciones(tamano) {
    document.getElementById("PanelAcciones").style.height = tamano;
    activePanel = "1";
}
function closePanelAcciones() {
    document.getElementById("PanelAcciones").style.height = "0";
    activePanel = "0";
}
function showPanel(panel) {
    document.getElementById(panel).style.display = "block";
}
function hidePanel(panel) {
    document.getElementById(panel).style.display = "none";
}
function hideAllPanels() {
    var panels = document.getElementById("PanelAcciones-Panel").children;
    for (i = 0; i < panels.length; i++)
        if (panels[i].className == "panel")
            hidePanel(panels[i].id);
    activePanel = "";
}

function setDatePickers() {
    var elementIds = ""
    var elements = document.getElementsByClassName('datePicker');

    for (var i = 0; i < elements.length; i++) {
        elementIds += "#" + elements[i].id + ", ";
    }
    if (elementIds.length > 0)
        elementIds = elementIds.substring(0, elementIds.length - 2);

    $(elementIds).datepicker();
    $(elementIds).datepicker("option", "showAnim", "slideDown");
    $(elementIds).datepicker("option", "dateFormat", "dd/M/yy");
    $(elementIds).datepicker({ minDate: -1, maxDate: -2 }).attr('readonly', 'readonly');
}

function abrirCerrarFiltros(height) {
    if (filtrosAbiertos == 1)
        cerrarFiltros();
    else
        abrirFiltros(height);
}
function abrirFiltros(height) {
    if (document.getElementById("SearchFilters") != null)
        document.getElementById("SearchFilters").style.height = height;
    filtrosAbiertos = 1;
    if (document.getElementById("VerFiltros") != null)
        document.getElementById("VerFiltros").value = "1";

    if (document.getElementById("btnFiltrosLn1") != null)
        document.getElementById("btnFiltrosLn1").setAttribute("d", "M0,6 5,1");
    if (document.getElementById("btnFiltrosLn2") != null)
        document.getElementById("btnFiltrosLn2").setAttribute("d", "M5,1 10,6");
}
function cerrarFiltros() {
    if (document.getElementById("SearchFilters") != null)
        document.getElementById("SearchFilters").style.height = "0";
    filtrosAbiertos = 0;
    if (document.getElementById("VerFiltros") != null)
        document.getElementById("VerFiltros").value = "0";

    if (document.getElementById("btnFiltrosLn1") != null)
        document.getElementById("btnFiltrosLn1").setAttribute("d", "M0,1 5,6");
    if (document.getElementById("btnFiltrosLn2") != null)
        document.getElementById("btnFiltrosLn2").setAttribute("d", "M5,6 10,1");
}
function verFiltros(height) {
    if (filtrosAbiertos == 1)
        abrirFiltros(height);
    else
        cerrarFiltros();
}

function copyToClipboard(id) {
    if (document.getElementById(id) != null) {
        var range = document.createRange();
        range.selectNode(document.getElementById(id));
        window.getSelection().removeAllRanges();
        window.getSelection().addRange(range);
        document.execCommand('copy');
        window.getSelection().removeAllRanges();
    }
}