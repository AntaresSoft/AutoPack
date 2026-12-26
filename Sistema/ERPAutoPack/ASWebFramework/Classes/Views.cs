using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ASWebFramework
{
    public abstract class Views
    {
        public class SystemSecurity
        {
            public struct UserLogView
            {
                public int ID { get; set; }
                public DateTime Fecha { get; set; }
                public string Descripcion { get; set; }
                public string Tipo { get; set; }
                public string Referencia { get; set; }
            }

            public static List<UserLogView> GetUserLog(int userId)
            {
                List<UserLogView> userLogVista;

                userLogVista = new List<UserLogView>();

                foreach (UserLog log in UserLog.GetListByUserID(userId))
                {
                    userLogVista.Add(new UserLogView
                    {
                        ID = log.UserID,
                        Fecha = log.Fecha,
                        Descripcion = log.Descripcion,
                        Tipo = log.Tipo
                    });
                }

                foreach (RegistryHeaderLog log in RegistryHeaderLog.GetListByUserID(userId))
                {
                    userLogVista.Add(new UserLogView
                    {
                        ID = log.UserID,
                        Fecha = log.Fecha,
                        Descripcion = log.Descripcion,
                        Tipo = log.ObjName,
                        Referencia = log.ObjRef
                    });
                }

                return userLogVista;
            }
        }

        public static class CotizacionVistas
        {
            public struct CotizacionVista
            {
                public int ID { get; set; }
                public string Numero { get; set; }
                public string SerieNumero { get; set; }
                public DateTime Fecha { get; set; }
                public int ClienteID { get; set; }
                public string ClienteNumero { get; set; }
                public string ClienteNombre { get; set; }
                public string ClienteRFC { get; set; }
                public string ClienteNombreFiscal { get; set; }
                public string Descripcion { get; set; }
                public double Total { get; set; }
                public int MonedaID { get; set; }
                public string MonedaClave { get; set; }
                public string Estatus { get; set; }
                public bool Guardado { get; set; }
                public bool Aprobado { get; set; }
                public bool Cancelado { get; set; }
            }

            public static List<CotizacionVista> GetCotizacionesVista(int empresaId, List<Cotizacion> cotizaciones)
            {
                Cliente cliente;
                Dictionary<int, Cliente> clientes;
                Dictionary<int, string> monedas;
                List<CotizacionVista> cotizacionesVista;

                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);

                cotizacionesVista = new List<CotizacionVista>();

                foreach (Cotizacion cotizacion in cotizaciones)
                {
                    cliente = clientes.ContainsKey(cotizacion.ClienteID) ? clientes[cotizacion.ClienteID] : new Cliente();
                    cotizacionesVista.Add(new CotizacionVista
                    {
                        ID = cotizacion.ID,
                        Numero = cotizacion.Folio,
                        SerieNumero = cotizacion.Folio,
                        Fecha = cotizacion.Fecha,
                        ClienteID = cotizacion.ClienteID,
                        ClienteNumero = cliente.Numero.ToString(),
                        ClienteNombre = cliente.Nombre,
                        ClienteRFC = cliente.RFC,
                        ClienteNombreFiscal = cliente.NombreFiscal,
                        Descripcion = cotizacion.DescripcionShortDisplay,
                        Total = cotizacion.Total,
                        MonedaID = cotizacion.MonedaID,
                        MonedaClave = monedas.ContainsKey(cotizacion.MonedaID) ? monedas[cotizacion.MonedaID] : null,
                        Estatus = cotizacion.Estatus,
                        Guardado = cotizacion.Guardado,
                        Aprobado = cotizacion.Aprobado,
                        Cancelado = cotizacion.Cancelado
                    });
                }

                return cotizacionesVista;
            }
        }

        public static class OrdenCompraVistas
        {
            public struct OrdenCompraVista
            {
                public int ID { get; set; }
                public string Numero { get; set; }
                public string SerieNumero { get; set; }
                public DateTime Fecha { get; set; }
                public int ProveedorID { get; set; }
                public string ProveedorNumero { get; set; }
                public string ProveedorNombre { get; set; }
                public string ProveedorRFC { get; set; }
                public string ProveedorNombreFiscal { get; set; }
                public string Descripcion { get; set; }
                public double Total { get; set; }
                public int MonedaID { get; set; }
                public string MonedaClave { get; set; }
                public string Estatus { get; set; }
                public bool Guardado { get; set; }
                public bool Aprobado { get; set; }
                public bool Cancelado { get; set; }
            }

            public static List<OrdenCompraVista> GetOrdenesCompraVista(int empresaId, List<OrdenCompra> ordenesCompra)
            {
                Proveedor proveedor;
                Dictionary<int, Proveedor> proveedores;
                Dictionary<int, string> monedas;
                List<OrdenCompraVista> ordenesCompraVista;

                proveedores = Proveedor.GetList(empresaId, false).ToDictionary(prov => prov.ID, prov => prov);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);

                ordenesCompraVista = new List<OrdenCompraVista>();

                foreach (OrdenCompra ordenCompra in ordenesCompra)
                {
                    proveedor = proveedores.ContainsKey(ordenCompra.ProveedorID) 
                        ? proveedores[ordenCompra.ProveedorID] : new Proveedor();
                    ordenesCompraVista.Add(new OrdenCompraVista
                    {
                        ID = ordenCompra.ID,
                        Numero = string.Format("{0}-{1}", ordenCompra.PrefijoNumero, ordenCompra.Numero),
                        SerieNumero = ordenCompra.Folio,
                        Fecha = ordenCompra.Fecha,
                        ProveedorID = ordenCompra.ProveedorID,
                        ProveedorNumero = proveedor.Numero.ToString(),
                        ProveedorNombre = proveedor.Nombre,
                        ProveedorRFC = proveedor.RFC,
                        ProveedorNombreFiscal = proveedor.NombreFiscal,
                        Descripcion = ordenCompra.DescripcionShortDisplay,
                        Total = ordenCompra.Total,
                        MonedaID = ordenCompra.MonedaID,
                        MonedaClave = monedas.ContainsKey(ordenCompra.MonedaID) ? monedas[ordenCompra.MonedaID] : null,
                        Estatus = ordenCompra.Estatus,
                        Guardado = ordenCompra.Guardado,
                        Aprobado = ordenCompra.Aprobado,
                        Cancelado = ordenCompra.Cancelado
                    });
                }

                return ordenesCompraVista;
            }
        }

        public static class FacturacionVistas
        {
            public struct ComprobanteVista
            {
                public int ID { get; set; }
                public string SerieNumero { get; set; }
                public DateTime Fecha { get; set; }
                public int ClienteID { get; set; }
                public string ClienteNombre { get; set; }
                public string ClienteRFC { get; set; }
                public string ClienteNombreFiscal { get; set; }
                public int ProveedorID { get; set; }
                public string ProveedorNombre { get; set; }
                public string ProveedorRFC { get; set; }
                public string ProveedorNombreFiscal { get; set; }
                public double Subtotal { get; set; }
                public double Descuento { get; set; }
                public double IVA { get; set; }
                public double Total { get; set; }
                public double Pago { get; set; }
                public double PagoPendiente { get; set; }
                public double Saldo { get; set; }
                public int MonedaID { get; set; }
                public string MonedaClave { get; set; }
                public double TipoCambio { get; set; }
                public DateTime? FechaTimbrado { get; set; }
                public string UUID { get; set; }
                public string FormaPago { get; set; }
                public string MetodoPago { get; set; }
                public bool Timbrado { get; set; }
                public bool Guardado { get; set; }
                public bool Cancelado { get; set; }
                public bool CancelacionPendiente { get; set; }
                public DateTime? FechaProgramadaPago { get; set; }
                public DateTime FechaSort { get => FechaProgramadaPago ?? FechaTimbrado ?? Fecha; }
                public bool PagoPorVencer { get; set; }
                public bool PagoVencido { get; set; }
                public bool Pagada { get; set; }
                public string EstatusPago { get; set; }
                public string TimbradoPor { get; set; }
            }

            public static List<ComprobanteVista> GetFacturasVista(int empresaId, List<Factura> facturas)
            {
                int diasNotVencimiento;
                DateTime? fechaProgramarPago;
                Cliente cliente;
                Dictionary<int, Cliente> clientes;
                Dictionary<int, string> usuarios;
                List<ComprobanteVista> facturasVista;

                diasNotVencimiento = SysSetting.GetSettingValueByKey(LocalConstants.SettingsKeys.Notificaciones.DiasVencimientoPago, 0);
                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                usuarios = AppUser.GetList(false, false, true).ToDictionary(usr => usr.ID, usr => usr.Name);

                facturasVista = new List<ComprobanteVista>();

                foreach (Factura factura in facturas)
                {
                    cliente = clientes.ContainsKey(factura.ClienteID) ? clientes[factura.ClienteID] : new Cliente();
                    fechaProgramarPago = factura.FechaProgramadaPago != null ? factura.FechaProgramadaPago :
                            clientes.ContainsKey(factura.ClienteID) ? Factura.GetFechaProgramacionPago(factura, clientes[factura.ClienteID]) : null;
                    facturasVista.Add(new ComprobanteVista
                    {
                        ID = factura.ID,
                        SerieNumero = factura.SerieNumero,
                        Fecha = factura.Fecha,
                        ClienteID = factura.ClienteID,
                        ClienteNombre = cliente.Nombre,
                        ClienteRFC = cliente.RFC,
                        ClienteNombreFiscal = string.IsNullOrWhiteSpace(cliente.NombreFiscal) ? cliente.Nombre : cliente.NombreFiscal,
                        Subtotal = factura.Subtotal,
                        Descuento = factura.Descuento,
                        IVA = factura.IVA,
                        Total = factura.Total,
                        Pago = factura.Pago,
                        PagoPendiente = factura.PagoPendiente,
                        Saldo = factura.Saldo,
                        MonedaID = factura.MonedaID,
                        MonedaClave = factura.MonedaClave,
                        TipoCambio = factura.TipoCambio,
                        FechaTimbrado = factura.FechaTimbrado,
                        UUID = factura.UUID,
                        FormaPago = factura.FormaPago,
                        MetodoPago = factura.MetodoPago,
                        Timbrado = factura.Timbrado,
                        Guardado = factura.Guardado,
                        Cancelado = factura.Cancelado,
                        FechaProgramadaPago = fechaProgramarPago,
                        PagoPorVencer = !factura.Cancelado && factura.Timbrado && !factura.Pagada && fechaProgramarPago < DateTime.Today.AddDays(diasNotVencimiento + 1),
                        PagoVencido = !factura.Cancelado && factura.Timbrado && !factura.Pagada && fechaProgramarPago < DateTime.Today,
                        Pagada = factura.Pagada,
                        EstatusPago = factura.EstatusPago,
                        TimbradoPor = factura.Timbrado && usuarios.ContainsKey(factura.UsuarioTimbraID) ? usuarios[factura.UsuarioTimbraID] : ""
                    });
                }

                return facturasVista;
            }
            public static List<ComprobanteVista> GetNotasCreditoVista(int empresaId, List<NotaCredito> notasCredito)
            {
                Cliente cliente;
                Dictionary<int, Cliente> clientes;
                Dictionary<int, string> usuarios;
                List<ComprobanteVista> notasCreditoVista;

                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                usuarios = AppUser.GetList(false, false, true).ToDictionary(usr => usr.ID, usr => usr.Name);

                notasCreditoVista = new List<ComprobanteVista>();

                foreach (NotaCredito notaCredito in notasCredito)
                {
                    cliente = clientes.ContainsKey(notaCredito.ClienteID) ? clientes[notaCredito.ClienteID] : new Cliente();
                    notasCreditoVista.Add(new ComprobanteVista
                    {
                        ID = notaCredito.ID,
                        SerieNumero = notaCredito.SerieNumero,
                        Fecha = notaCredito.Fecha,
                        ClienteID = notaCredito.ClienteID,
                        ClienteNombre = cliente.Nombre,
                        ClienteRFC = cliente.RFC,
                        ClienteNombreFiscal = string.IsNullOrWhiteSpace(cliente.NombreFiscal) ? cliente.Nombre : cliente.NombreFiscal,
                        Subtotal = notaCredito.Subtotal,
                        Descuento = notaCredito.Descuento,
                        IVA = notaCredito.IVA,
                        Total = notaCredito.Total,
                        MonedaID = notaCredito.MonedaID,
                        MonedaClave = notaCredito.MonedaClave,
                        TipoCambio = notaCredito.TipoCambio,
                        FechaTimbrado = notaCredito.FechaTimbrado,
                        UUID = notaCredito.UUID,
                        FormaPago = notaCredito.FormaPago,
                        MetodoPago = notaCredito.MetodoPago,
                        Timbrado = notaCredito.Timbrado,
                        Guardado = notaCredito.Guardado,
                        Cancelado = notaCredito.Cancelado,
                        TimbradoPor = notaCredito.Timbrado && usuarios.ContainsKey(notaCredito.UsuarioTimbraID) ? usuarios[notaCredito.UsuarioTimbraID] : ""
                    });
                }

                return notasCreditoVista;
            }
            public static List<ComprobanteVista> GetComprobantesPagoVista(int empresaId, List<ComprobantePago> pagos)
            {
                Cliente cliente;
                Dictionary<int, Cliente> clientes;
                Dictionary<int, string> usuarios;
                List<ComprobanteVista> pagosVista;

                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                usuarios = AppUser.GetList(false, false, true).ToDictionary(usr => usr.ID, usr => usr.Name);

                pagosVista = new List<ComprobanteVista>();

                foreach (ComprobantePago pago in pagos)
                {
                    cliente = clientes.ContainsKey(pago.ClienteID) ? clientes[pago.ClienteID] : new Cliente();
                    pagosVista.Add(new ComprobanteVista
                    {
                        ID = pago.ID,
                        SerieNumero = pago.SerieNumero,
                        Fecha = pago.Fecha,
                        ClienteID = pago.ClienteID,
                        ClienteNombre = cliente.Nombre,
                        ClienteRFC = cliente.RFC,
                        ClienteNombreFiscal = string.IsNullOrWhiteSpace(cliente.NombreFiscal) ? cliente.Nombre : cliente.NombreFiscal,
                        Total = pago.TotalPago,
                        TipoCambio = pago.TipoCambio,
                        FechaTimbrado = pago.FechaTimbrado,
                        UUID = pago.UUID,
                        FormaPago = pago.FormaPago,
                        MetodoPago = pago.MetodoPago,
                        Timbrado = pago.Timbrado,
                        Guardado = pago.Guardado,
                        Cancelado = pago.Cancelado,
                        TimbradoPor = pago.Timbrado && usuarios.ContainsKey(pago.UsuarioTimbraID) ? usuarios[pago.UsuarioTimbraID] : ""
                    });
                }

                return pagosVista;
            }
        }

        public static class ReportesVistas
        {
            public struct HistorialVentaFacturaVista
            {
                public int FacturaID { get; set; }
                public int ClienteID { get; set; }
                public DateTime Fecha { get; set; }
                public string Factura { get; set; }
                public double VentaTotal { get; set; }
                public double InversionTotal { get; set; }
                public double GananciaTotal => VentaTotal - InversionTotal;
                public List<HistorialVentaVista> Detalle { get; set; }
                public bool MostrarTotales => Detalle?.Count > 1;
            }
            public struct HistorialVentaVista
            {
                public int FacturaID { get; set; }
                public int ProductoID { get; set; }
                public int GastoID { get; set; }
                public DateTime Fecha { get; set; }
                public string NumParte { get; set; }
                public string Factura { get; set; }
                public string Descripcion { get; set; }
                public string Cliente { get; set; }
                public string OrdenCompra { get; set; }
                public double Venta { get; set; }
                public double Inversion { get; set; }
                public double Ganancia => EsGasto ? 0 : Venta - Inversion;
                public List<HistorialCostos> CostosUnitarios { get; set; }
                public bool First { get; set; }
                internal bool EsGasto { get; set; }
            }
            public struct HistorialCostos
            {
                public int ProductoID { get; set; }
                public double CostoUnitario { get; set; }
                public double Cantidad { get; set; }
            }
            public struct OrdenesCompraVista
            {
                public int OrdenCompraID { get; set; }
                public string OrdenCompraNumero { get; set; }
                public DateTime OrdenCompraFecha { get; set; }
                public string OrdenCompraTerminosPago { get; set; }
                public double OrdenCompraSubtotal { get; set; }
                public double OrdenCompraImpuesto { get; set; }
                public double OrdenCompraTotal { get; set; }
                public string OrdenCompraMoneda { get; set; }
                public double OrdenCompraTipoCambio { get; set; }
                public string OrdenCompraCliente { get; set; }
                public string OrdenCompraClienteCiudad { get; set; }
                public string OrdenCompraClienteEstado { get; set; }
                public string OrdenCompraRelacionadaNumero { get; set; }
                public int OrdenCompraClienteID { get; set; }
                public string FacturasCliente { get; set; }
                public string FacturasProveedor { get; set; }
                public double FacturasProveedorSubtotal { get; set; }
                public double FacturasProveedorTotal { get; set; }
                public double Utilidad => OrdenCompraSubtotal - FacturasProveedorSubtotal;
                public double Porcentaje => 1 - FacturasProveedorSubtotal / OrdenCompraSubtotal;

            }
        }
    }
}