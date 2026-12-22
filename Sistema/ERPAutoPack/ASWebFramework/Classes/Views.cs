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
                public int VendedorID { get; set; }
                public string VendedorNombre { get; set; }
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
                Dictionary<int, string> monedas, vendedores;
                List<CotizacionVista> cotizacionesVista;

                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);
                vendedores = Vendedor.GetList(empresaId).ToDictionary(ven => ven.ID, ven => ven.Nombre);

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
                        VendedorID = cotizacion.VendedorID,
                        VendedorNombre = vendedores.ContainsKey(cotizacion.VendedorID) ? vendedores[cotizacion.VendedorID] : null,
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
                public bool Recibido { get; set; }
                public bool RecibidoParcial { get; set; }
                public bool Cancelado { get; set; }
            }

            public static List<OrdenCompraVista> GetOrdenesCompraVista(int empresaId, List<OrdenCompra> ordenesCompra)
            {
                Proveedor proveedor;
                Cliente cliente;
                Dictionary<int, Proveedor> proveedores;
                Dictionary<int, Cliente> clientes;
                Dictionary<int, string> monedas;
                List<OrdenCompraVista> ordenesCompraVista;

                proveedores = Proveedor.GetList(empresaId, false).ToDictionary(prov => prov.ID, prov => prov);
                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);

                ordenesCompraVista = new List<OrdenCompraVista>();

                foreach (OrdenCompra ordenCompra in ordenesCompra)
                {
                    proveedor = ordenCompra.TipoOrdenCompra == OrdenCompra.TiposOrdenCompra.Emitido && proveedores.ContainsKey(ordenCompra.ProveedorID) 
                        ? proveedores[ordenCompra.ProveedorID] : new Proveedor();
                    cliente = ordenCompra.TipoOrdenCompra == OrdenCompra.TiposOrdenCompra.Recibido && clientes.ContainsKey(ordenCompra.ClienteID) 
                        ? clientes[ordenCompra.ClienteID] : new Cliente();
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
                        ClienteID = ordenCompra.ProveedorID,
                        ClienteNumero = cliente.Numero.ToString(),
                        ClienteNombre = cliente.Nombre,
                        ClienteRFC = cliente.RFC,
                        ClienteNombreFiscal = cliente.NombreFiscal,
                        Descripcion = ordenCompra.DescripcionShortDisplay,
                        Total = ordenCompra.Total,
                        MonedaID = ordenCompra.MonedaID,
                        MonedaClave = monedas.ContainsKey(ordenCompra.MonedaID) ? monedas[ordenCompra.MonedaID] : null,
                        Estatus = ordenCompra.Estatus,
                        Guardado = ordenCompra.Guardado,
                        Aprobado = ordenCompra.Aprobado,
                        Recibido = ordenCompra.Recibido,
                        RecibidoParcial = ordenCompra.RecibidoParcial,
                        Cancelado = ordenCompra.Cancelado
                    });
                }

                return ordenesCompraVista;
            }
        }

        public static class RemisionVistas
        {
            public struct RemisionVista
            {
                public int ID { get; set; }
                public int Numero { get; set; }
                public string SerieNumero { get; set; }
                public DateTime Fecha { get; set; }
                public int ClienteID { get; set; }
                public string ClienteNumero { get; set; }
                public string ClienteNombre { get; set; }
                public string ClienteRFC { get; set; }
                public string ClienteNombreFiscal { get; set; }
                public int VendedorID { get; set; }
                public string VendedorNombre { get; set; }
                public string Descripcion { get; set; }
                public double Total { get; set; }
                public int MonedaID { get; set; }
                public string MonedaClave { get; set; }
                public string Estatus { get; set; }
                public bool Guardado { get; set; }
                public bool Cancelado { get; set; }
                public bool AplicarInventario { get; set; }
                public bool InventarioProcesado { get; set; }
                public string Factura { get; set; }
                public string EstatusEntrega { get; set; }
            }

            public static List<RemisionVista> GetRemisionesVista(int empresaId, List<Remision> remisiones)
            {
                string serie;
                Cliente cliente;
                Dictionary<int, Cliente> clientes;
                Dictionary<int, string> monedas, vendedores, facturas;
                List<RemisionVista> remisionesVista;

                serie = ControlFolio.GetSerieSingleSerie(empresaId, ControlFolio.TipoFolio.Remisiones);
                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);
                vendedores = Vendedor.GetList(empresaId).ToDictionary(ven => ven.ID, ven => ven.Nombre);
                facturas = Factura.GetFacturasEmitidas(empresaId, incluir_cancelados: true).ToDictionary(f => f.ID, f => f.SerieNumero);

                remisionesVista = new List<RemisionVista>();

                foreach (Remision remision in remisiones)
                {
                    cliente = clientes.ContainsKey(remision.ClienteID) ? clientes[remision.ClienteID] : new Cliente();
                    remisionesVista.Add(new RemisionVista
                    {
                        ID = remision.ID,
                        Numero = remision.Numero,
                        SerieNumero = string.Format("{0}{1}", serie, remision.Numero),
                        Fecha = remision.Fecha,
                        ClienteID = remision.ClienteID,
                        ClienteNumero = cliente.Numero.ToString(),
                        ClienteNombre = cliente.Nombre,
                        ClienteRFC = cliente.RFC,
                        ClienteNombreFiscal = cliente.NombreFiscal,
                        VendedorID = remision.VendedorID,
                        VendedorNombre = vendedores.ContainsKey(remision.VendedorID) ? vendedores[remision.VendedorID] : null,
                        Descripcion = remision.DescripcionShortDisplay,
                        Total = remision.Total,
                        MonedaID = remision.MonedaID,
                        MonedaClave = monedas.ContainsKey(remision.MonedaID) ? monedas[remision.MonedaID] : null,
                        Estatus = remision.Estatus,
                        Guardado = remision.Guardado,
                        Cancelado = remision.Cancelado,
                        AplicarInventario = remision.AplicarInventario,
                        InventarioProcesado = remision.InventarioProcesado,
                        Factura = !remision.FacturaCreada || !facturas.ContainsKey(remision.FacturaID) ? "-" : facturas[remision.FacturaID],
                        EstatusEntrega = remision.EstatusEntrega == 0 ? "En Progreso" : remision.EstatusEntrega == 1 ? "Parcial" : "Entregada"
                    });
                }

                return remisionesVista;
            }
        }

        public static class GastoVistas
        {
            public struct GastoVista
            {
                public int ID { get; set; }
                public int Numero { get; set; }
                public string SerieNumero { get; set; }
                public DateTime Fecha { get; set; }
                public string Concepto { get; set; }
                public double Subtotal { get; set; }
                public double IVAPorc { get; set; }
                public double IVA => Subtotal * IVAPorc;
                public double Importe { get; set; }
                public int MonedaID { get; set; }
                public string MonedaClave { get; set; }
                public double TipoCambio { get; set; }
                public int ClienteID { get; set; }
                public string ClienteNombre { get; set; }
                public int FacturaID { get; set; }
                public string FacturaFolio { get; set; }
                public int FacturaDetalleID { get; set; }
                public string ProductoCodigo { get; set; }
                public int OrdenCompraID { get; set; }
                public string OrdenCompraFolio { get; set; }
                public bool Cancelado { get; set; }
            }

            public static List<GastoVista> GetGastosVista(int empresaId, List<Gasto> gastos)
            {
                string serie;
                Cliente cliente;
                Dictionary<int, Cliente> clientes;
                Dictionary<int, string> monedas;
                List<GastoVista> gastosVista;

                serie = ControlFolio.GetSerieSingleSerie(empresaId, ControlFolio.TipoFolio.Gastos);
                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);

                gastosVista = new List<GastoVista>();

                foreach (Gasto gasto in gastos)
                {
                    cliente = clientes.ContainsKey(gasto.ClienteID) ? clientes[gasto.ClienteID] : new Cliente();
                    gastosVista.Add(new GastoVista
                    {
                        ID = gasto.ID,
                        Numero = gasto.Numero,
                        SerieNumero = string.Format("{0}{1}", serie, gasto.Numero),
                        Fecha = gasto.Fecha,
                        Concepto = gasto.Concepto,
                        Subtotal = gasto.Subtotal,
                        IVAPorc = gasto.IVA,
                        Importe = gasto.Total,
                        MonedaID = gasto.MonedaID,
                        MonedaClave = monedas.ContainsKey(gasto.MonedaID) ? monedas[gasto.MonedaID] : null,
                        TipoCambio = gasto.TipoCambio,
                        ClienteID = gasto.ClienteID,
                        ClienteNombre = cliente.Nombre,
                        FacturaID = gasto.FacturaID,
                        FacturaFolio = gasto.FacturaFolio,
                        FacturaDetalleID = gasto.FacturaDetalleID,
                        ProductoCodigo = gasto.ProductoCodigo,
                        OrdenCompraID = gasto.OrdenCompraID,
                        OrdenCompraFolio = gasto.OrdenCompraFolio,
                        Cancelado = gasto.Cancelado
                    });
                }

                return gastosVista;
            }
        }

        public static class CuentasPorPagarVistas
        {
            public struct CuentaPorPagarVista
            {
                public int ID { get; set; }
                public DateTime FechaEmision { get; set; }
                public int ProveedorID { get; set; }
                public string ProveedorNumero { get; set; }
                public string ProveedorNombre { get; set; }
                public string Descripcion { get; set; }
                public string Factura { get; set; }
                public double Total { get; set; }
                public double Pago { get; set; }
                public double Saldo { get; set; }
                public int MonedaID { get; set; }
                public string MonedaClave { get; set; }
                public double TipoCambio { get; set; }
                public double SaldoMXN { get => MonedaClave == "MXN" ? Saldo : Saldo * TipoCambio; }
                public string Estatus { get; set; }
                public bool PagoParcial { get; set; }
                public bool Pagado { get; set; }
                public bool Cancelado { get; set; }
                public DateTime? FechaPagado { get; set; }
                public DateTime? FechaProgramadaPago { get; set; }
                public DateTime FechaSort { get => FechaProgramadaPago ?? FechaEmision; }
                public bool PagoPorVencer { get; set; }
                public bool PagoVencido { get; set; }
            }

            public static List<CuentaPorPagarVista> GetCuentasPorPagarVista(int empresaId, List<CuentaPorPagar> cuentasPorPagar, double tipoCambio, string buscar = null)
            {
                int diasNotVencimiento;
                Proveedor proveedor;
                Dictionary<int, Proveedor> proveedores;
                Dictionary<int, string> monedas;
                List<CuentaPorPagarVista> cuentasPorPagarVista;

                diasNotVencimiento = SysSetting.GetSettingValueByKey(LocalConstants.SettingsKeys.Notificaciones.DiasVencimientoPago, 0);
                proveedores = Proveedor.GetList(empresaId, false).ToDictionary(prv => prv.ID, prv => prv);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);

                cuentasPorPagarVista = new List<CuentaPorPagarVista>();

                foreach (CuentaPorPagar cuentaPorPagar in cuentasPorPagar)
                {
                    proveedor = proveedores.ContainsKey(cuentaPorPagar.ProveedorID) ? proveedores[cuentaPorPagar.ProveedorID] : new Proveedor();
                    cuentasPorPagarVista.Add(new CuentaPorPagarVista
                    {
                        ID = cuentaPorPagar.ID,
                        FechaEmision = cuentaPorPagar.FechaEmision,
                        ProveedorID = cuentaPorPagar.ProveedorID,
                        ProveedorNumero = proveedor.Numero.ToString(),
                        ProveedorNombre = proveedor.Nombre,
                        Descripcion = cuentaPorPagar.Descripcion,
                        Factura = cuentaPorPagar.Factura,
                        Total = cuentaPorPagar.Total,
                        Pago = cuentaPorPagar.Pago,
                        Saldo = cuentaPorPagar.Saldo,
                        MonedaID = cuentaPorPagar.MonedaID,
                        MonedaClave = monedas.ContainsKey(cuentaPorPagar.MonedaID) ? monedas[cuentaPorPagar.MonedaID] : null,
                        TipoCambio = tipoCambio,
                        Estatus = cuentaPorPagar.Estatus,
                        PagoParcial = !cuentaPorPagar.Cancelado && !cuentaPorPagar.Pagado && cuentaPorPagar.Pago > 0,
                        Pagado = cuentaPorPagar.Pagado,
                        Cancelado = cuentaPorPagar.Cancelado,
                        FechaPagado = cuentaPorPagar.FechaPagado,
                        FechaProgramadaPago = cuentaPorPagar.FechaProgramadaPago,
                        PagoPorVencer = !cuentaPorPagar.Cancelado && !cuentaPorPagar.Pagado && cuentaPorPagar.FechaProgramadaPago < DateTime.Today.AddDays(diasNotVencimiento + 1),
                        PagoVencido = !cuentaPorPagar.Cancelado && !cuentaPorPagar.Pagado && cuentaPorPagar.FechaProgramadaPago < DateTime.Today
                    });
                }

                buscar = buscar?.ToLower();
                if (string.IsNullOrWhiteSpace(buscar))
                    return cuentasPorPagarVista;
                else
                    return cuentasPorPagarVista.Where(cpp =>
                    (cpp.Descripcion ?? "").ToLower().Contains(buscar) ||
                    (cpp.Factura ?? "").ToLower().Contains(buscar) ||
                    (cpp.ProveedorNombre ?? "").ToLower().Contains(buscar)).ToList();
            }
        }

        public static class OportunidadesVistas
        {
            public struct OportunidadVista
            {
                public int ID { get; set; }
                public int Numero { get; set; }
                public DateTime FechaCreado { get; set; }
                public int ClienteID { get; set; }
                public string Cliente { get; set; }
                public Oportunidad.TiposProyecto TipoProyecto { get; set; }
                public string Planta { get; set; }
                public string Proyecto { get; set; }
                public double Monto { get; set; }
                public int MonedaID { get; set; }
                public string MonedaClave { get; set; }
                public int Prioridad { get; set; }
                public string Responsables { get; set; }
                public string Estatus { get; set; }
                public double AvancePorc { get; set; }
                public double OportunidadPorc { get; set; }
                public DateTime? FechaConclusion { get; set; }
                public bool FechaPorVencer { get; set; }
                public bool FechaVencida { get; set; }
                public bool EnProceso { get; set; }
                public bool Ganada { get; set; }
                public bool Perdida { get; set; }
                public bool Cancelado { get; set; }
            }

            public static List<OportunidadVista> GetOportunidadesVista(int empresaId, List<Oportunidad> oportunidades,
                string sortBy = null, string buscar = null)
            {
                Cliente cliente;
                Dictionary<int, Cliente> clientes;
                Dictionary<int, string> monedas;
                List<OportunidadVista> oportunidadesVista;

                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);

                oportunidadesVista = new List<OportunidadVista>();

                foreach (Oportunidad oportunidad in oportunidades)
                {
                    cliente = clientes.ContainsKey(oportunidad.ClienteID) ? clientes[oportunidad.ClienteID] : new Cliente();
                    oportunidadesVista.Add(new OportunidadVista
                    {
                        ID = oportunidad.ID,
                        Numero = oportunidad.Numero,
                        FechaCreado = oportunidad.FechaCreado,
                        ClienteID = oportunidad.ClienteID,
                        Cliente = cliente?.Nombre,
                        TipoProyecto = oportunidad.TipoProyecto,
                        Planta = oportunidad.Planta,
                        Proyecto = oportunidad.Proyecto,
                        Monto = oportunidad.Monto,
                        MonedaID = oportunidad.MonedaID,
                        MonedaClave = monedas.ContainsKey(oportunidad.MonedaID) ? monedas[oportunidad.MonedaID] : null,
                        Prioridad = oportunidad.Prioridad,
                        Responsables = oportunidad.Responsables,
                        Estatus = oportunidad.CurrentEstatus,
                        AvancePorc = oportunidad.AvancePorc,
                        OportunidadPorc = oportunidad.OportunidadPorc,
                        FechaConclusion = oportunidad.FechaConclusion,
                        FechaPorVencer = oportunidad.FechaPorVencer,
                        FechaVencida = oportunidad.FechaVencida,
                        EnProceso = !oportunidad.Cancelado && oportunidad.Estatus == Oportunidad.TiposEstatus.EnProceso,
                        Ganada = !oportunidad.Cancelado && oportunidad.Estatus == Oportunidad.TiposEstatus.Ganada,
                        Perdida = !oportunidad.Cancelado && oportunidad.Estatus == Oportunidad.TiposEstatus.Perdida,
                        Cancelado = oportunidad.Cancelado
                    });
                }

                if (sortBy != null)
                    switch (sortBy)
                    {
                        case "Cliente": oportunidadesVista = oportunidadesVista.OrderBy(rep => rep.Cliente).ToList(); break;
                        
                        case "ClienteD": oportunidadesVista = oportunidadesVista.OrderByDescending(rep => rep.Cliente).ToList(); break;
                    }

                buscar = buscar?.ToLower();
                if (string.IsNullOrWhiteSpace(buscar))
                    return oportunidadesVista;
                else
                    return oportunidadesVista.Where(op =>
                    op.Numero.ToString() == buscar ||
                    (op.Planta ?? "").ToLower().Contains(buscar) ||
                    (op.Cliente ?? "").ToLower().Contains(buscar) ||
                    (op.Proyecto ?? "").ToLower().Contains(buscar) ||
                    op.TipoProyecto.ToString().ToLower().Contains(buscar) ||
                    (op.Responsables ?? "").ToLower().Contains(buscar)).ToList();
            }
        }

        public static class InventarioVistas
        {
            public struct Inventario
            {
                public int ProductoID { get; set; }
                public string ProductoCodigo { get; set; }
                public string ProductoNombre { get; set; }
                public double Cantidad { get; set; }
                public int UnidadMedidaID { get; set; }
                public string UnidadMedida { get; set; }
                public int AlmacenID { get; set; }
                public string Almacen { get; set; }
                public int LocalidadID { get; set; }
                public string Localidad { get; set; }
                public double ProductoMinimo { get; set; }
                public double ProductoMaximo { get; set; }
                public string ProductoCuenta { get; set; }
                public double CostoUnitario { get; set; }
                public double CostoTotal => Cantidad * CostoUnitario;
                public string Moneda { get; set; }
            }
            public struct ProductoBajoMinimo
            {
                public int ProductoID { get; set; }
                public string ProductoCodigo { get; set; }
                public string ProductoNombre { get; set; }
                public int UnidadMedidaID { get; set; }
                public string UnidadMedida { get; set; }
                public double Cantidad { get; set; }
                public double Minimo { get; set; }
                public double Maximo { get; set; }
                public double EnOrden { get; set; }
                public double CantidadReorden => Reordenar ? Maximo - Cantidad - EnOrden : 0;
                public int ProveedorID { get; set; }
                public string ProveedorNombre { get; set; }
                public double Costo { get; set; }
                public bool Reordenar => Cantidad + EnOrden < Maximo;
                public bool PorRecibir => EnOrden > 0;
            }
            public struct ProductoMovimiento
            {
                public DateTime Fecha { get; set; }
                public string Tipo { get; set; }
                public string Almacen { get; set; }
                public string Localidad { get; set; }
                public double Cantidad { get; set; }
                public string UnidadMedida { get; set; }
                public string Origen { get; set; }
                public string Referencia { get; set; }
            }
            public struct ConteoCiclicoVista
            {
                public int ID { get; set; }
                public DateTime Fecha { get; set; }
                public int Numero { get; set; }
                public string CreadoPor { get; set; }
                public bool Capturado { get; set; }
                public bool Completado { get; set; }
                public DateTime? FechaCompletado { get; set; }
                public bool Cancelado { get; set; }
            }
            public struct ConteoCiclicoRegistroVista
            {
                public int ID { get; set; }
                public int AlmacenID { get; set; }
                public int LocalidadID { get; set; }
                public string LocalidadCodigo { get; set; }
                public int ProductoID { get; set; }
                public string ProductoCodigo { get; set; }
                public string ProductoNombre { get; set; }
                public int UnidadMedidaID { get; set; }
                public string UnidadMedidaAbreviacion { get; set; }
                public double CantidadActual { get; set; }
                public double CantidadNueva { get; set; }
                public bool Capturado { get; set; }
                public bool Ajuste => Capturado && CantidadActual != CantidadNueva;
                public string TipoAjuste => !Ajuste ? "" : CantidadActual < CantidadNueva ? "ENTRADA" : "SALIDA";
                public double CantidadAjuste => CantidadActual < CantidadNueva ? CantidadNueva - CantidadActual : CantidadActual - CantidadNueva;
            }
            public struct HistorialCosto
            {
                public int ExistenciaCostoID { get; set; }
                public DateTime Fecha { get; set; }
                public int ProductoID { get; set; }
                public string ProductoCodigo { get; set; }
                public string ProductoNombre { get; set; }
                public int AlmacenID { get; set; }
                public string Almacen { get; set; }
                public double Costo { get; set; }
                public int MonedaID { get; set; }
                public string MonedaClave { get; set; }
                public double Cantidad { get; set; }
                public int UnidadMedidaID { get; set; }
                public string UnidadMedida { get; set; }
            }

            public static List<Inventario> GetInventario(int empresaId, int almacenId = -1, int? localidadId = null)
            {
                Almacen almacen;
                Localidad localidad;
                Dictionary<int, Producto> productos;
                Dictionary<int, string> unidadesMedida, almacenes, localidades, inventarioAgregado;
                Dictionary<Tuple<int, int, int>, double> productosUltimoCosto;
                List<Inventario> inventario;
                List<Existencia> existencias;
                Tuple<int, int, int> existenciaCostoKey;

                almacen = null;
                localidad = null;
                if (almacenId != -1 && (localidadId ?? -1) == -1)
                    almacen = new Almacen(almacenId);
                else if ((localidadId ?? -1) != -1)
                {
                    localidad = new Localidad(localidadId.Value);
                    almacen = localidad.Almacen;
                }

                productos = Producto.GetList(empresaId).Where(p => p.AplicarInventario).ToDictionary(p => p.ID, p => p);
                unidadesMedida = UnidadMedida.GetList(empresaId).ToDictionary(um => um.ID, um => um.Abreviacion);
                productosUltimoCosto = ExistenciaCosto.GetExistenciaCostoUltimo();

                inventario = new List<Inventario>();
                inventarioAgregado = new Dictionary<int, string>();

                // Mostrar existencia de todos los productos en todos los almacenes,
                // incluir productos sin existencia
                if (almacenId == -1 && (localidadId ?? -1) == -1)
                {
                    almacenes = Almacen.GetList(empresaId).ToDictionary(a => a.ID, a => a.Nombre);
                    localidades = Localidad.GetList().ToDictionary(l => l.ID, l => l.Nombre);
                    existencias = Existencia.GetExistencias();

                    foreach (var existencia in existencias.GroupBy(e => new { e.AlmacenID, e.LocalidadID, e.ProductoID, e.UnidadMedidaID }))
                    {
                        if (productos.ContainsKey(existencia.Key.ProductoID) && existencia.Sum(e => e.Cantidad) != 0)
                        {
                            existenciaCostoKey = new Tuple<int, int, int>(
                                existencia.Key.ProductoID,
                                existencia.Key.AlmacenID,
                                existencia.Key.UnidadMedidaID);

                            inventario.Add(new Inventario
                            {
                                ProductoID = existencia.Key.ProductoID,
                                ProductoCodigo = productos[existencia.Key.ProductoID].Codigo,
                                ProductoNombre = productos[existencia.Key.ProductoID].Nombre,
                                Cantidad = existencia.Sum(e => e.Cantidad),
                                UnidadMedidaID = existencia.Key.UnidadMedidaID,
                                UnidadMedida = unidadesMedida.ContainsKey(existencia.Key.UnidadMedidaID) ? unidadesMedida[existencia.Key.UnidadMedidaID] : "-",
                                AlmacenID = existencia.Key.AlmacenID,
                                Almacen = almacenes.ContainsKey(existencia.Key.AlmacenID) ? (almacenes[existencia.Key.AlmacenID] ?? "-") : "-",
                                LocalidadID = existencia.Key.LocalidadID,
                                Localidad = localidades.ContainsKey(existencia.Key.LocalidadID) ? (localidades[existencia.Key.LocalidadID] ?? "-") : "-",
                                ProductoMinimo = productos[existencia.Key.ProductoID].Minimo,
                                ProductoMaximo = productos[existencia.Key.ProductoID].Maximo,
                                ProductoCuenta = productos[existencia.Key.ProductoID].Cuenta,
                                CostoUnitario = productosUltimoCosto.ContainsKey(existenciaCostoKey) ? productosUltimoCosto[existenciaCostoKey] : productos[existencia.Key.ProductoID].CostoUnitario,
                                Moneda = productos[existencia.Key.ProductoID].MonedaPrecioClave
                            });

                            if (!inventarioAgregado.ContainsKey(existencia.Key.ProductoID))
                                inventarioAgregado.Add(existencia.Key.ProductoID, null);
                        }
                    }

                    // Agregar productos con existencia 0
                    foreach (int productoId in productos.Select(p => p.Key))
                    {
                        if (!inventarioAgregado.ContainsKey(productoId))
                        {
                            inventario.Add(new Inventario
                            {
                                ProductoID = productoId,
                                ProductoCodigo = productos[productoId].Codigo,
                                ProductoNombre = productos[productoId].Nombre,
                                Cantidad = 0,
                                UnidadMedidaID = productos[productoId].UnidadMedidaSalidaID,
                                UnidadMedida = unidadesMedida.ContainsKey(productos[productoId].UnidadMedidaSalidaID) ? unidadesMedida[productos[productoId].UnidadMedidaSalidaID] : "-",
                                AlmacenID = -1,
                                Almacen = "-",
                                LocalidadID = -1,
                                Localidad = "-",
                                ProductoMinimo = productos[productoId].Minimo,
                                ProductoMaximo = productos[productoId].Maximo,
                                ProductoCuenta = productos[productoId].Cuenta,
                                CostoUnitario = productos[productoId].CostoUnitario,
                                Moneda = productos[productoId].MonedaPrecioClave
                            });
                        }
                    }
                }
                // Existencias por almacen, todas localidades
                else if (localidadId == null)
                {
                    localidades = Localidad.GetList().ToDictionary(l => l.ID, l => l.Nombre);
                    existencias = Existencia.GetExistenciaAlmacen(almacen.ID);
                    
                    foreach (var existencia in existencias.GroupBy(e => new { e.LocalidadID, e.ProductoID, e.UnidadMedidaID }))
                    {
                        existenciaCostoKey = new Tuple<int, int, int>(
                                existencia.Key.ProductoID,
                                almacen.ID,
                                existencia.Key.UnidadMedidaID);

                        if (productos.ContainsKey(existencia.Key.ProductoID) && existencia.Sum(e => e.Cantidad) != 0)
                            inventario.Add(new Inventario
                            {
                                ProductoID = existencia.Key.ProductoID,
                                ProductoCodigo = productos[existencia.Key.ProductoID].Codigo,
                                ProductoNombre = productos[existencia.Key.ProductoID].Nombre,
                                Cantidad = existencia.Sum(e => e.Cantidad),
                                UnidadMedidaID = existencia.Key.UnidadMedidaID,
                                UnidadMedida = unidadesMedida.ContainsKey(existencia.Key.UnidadMedidaID) ? unidadesMedida[existencia.Key.UnidadMedidaID] : "-",
                                AlmacenID = almacen.ID,
                                Almacen = almacen.Nombre,
                                LocalidadID = existencia.Key.LocalidadID,
                                Localidad = localidades.ContainsKey(existencia.Key.LocalidadID) ? (localidades[existencia.Key.LocalidadID] ?? "-") : "-",
                                ProductoMinimo = productos[existencia.Key.ProductoID].Minimo,
                                ProductoMaximo = productos[existencia.Key.ProductoID].Maximo,
                                ProductoCuenta = productos[existencia.Key.ProductoID].Cuenta,
                                CostoUnitario = productosUltimoCosto.ContainsKey(existenciaCostoKey) ? productosUltimoCosto[existenciaCostoKey] : productos[existencia.Key.ProductoID].CostoUnitario,
                                Moneda = productos[existencia.Key.ProductoID].MonedaPrecioClave
                            });
                    }
                }
                // Existencias por localidad
                else
                {
                    if (localidadId.Value == -1)
                        existencias = Existencia.GetExistenciaAlmacen(almacenId).Where(e => e.LocalidadID == -1).ToList();
                    else
                        existencias = Existencia.GetExistenciaLocalidad(localidadId.Value);

                    foreach (var existencia in existencias.GroupBy(e => new { e.ProductoID, e.UnidadMedidaID }))
                    {
                        existenciaCostoKey = new Tuple<int, int, int>(
                            existencia.Key.ProductoID,
                            almacen.ID,
                            existencia.Key.UnidadMedidaID);

                        if (productos.ContainsKey(existencia.Key.ProductoID) && existencia.Sum(e => e.Cantidad) != 0)
                            inventario.Add(new Inventario
                            {
                                ProductoID = existencia.Key.ProductoID,
                                ProductoCodigo = productos[existencia.Key.ProductoID].Codigo,
                                ProductoNombre = productos[existencia.Key.ProductoID].Nombre,
                                Cantidad = existencia.Sum(e => e.Cantidad),
                                UnidadMedidaID = existencia.Key.UnidadMedidaID,
                                UnidadMedida = unidadesMedida.ContainsKey(existencia.Key.UnidadMedidaID) ? unidadesMedida[existencia.Key.UnidadMedidaID] : "-",
                                AlmacenID = almacen.ID,
                                Almacen = almacen.Nombre,
                                LocalidadID = localidad == null ? -1 : localidad.ID,
                                Localidad = localidad?.Codigo ?? "-",
                                ProductoMinimo = productos[existencia.Key.ProductoID].Minimo,
                                ProductoMaximo = productos[existencia.Key.ProductoID].Maximo,
                                ProductoCuenta = productos[existencia.Key.ProductoID].Cuenta,
                                CostoUnitario = productosUltimoCosto.ContainsKey(existenciaCostoKey) ? productosUltimoCosto[existenciaCostoKey] : productos[existencia.Key.ProductoID].CostoUnitario,
                                Moneda = productos[existencia.Key.ProductoID].MonedaPrecioClave
                            });
                    }
                }

                return inventario;
            }
            public static List<Inventario> GetInventarioProducto(int productoId)
            {
                Producto producto;
                Dictionary<int, string> unidadesMedida, almacenes, localidades;
                Dictionary<Tuple<int, int, int>, double> productosUltimoCosto;
                List<Inventario> inventario;
                List<Existencia> existencias;
                Tuple<int, int, int> existenciaCostoKey;

                producto = new Producto(productoId);
                unidadesMedida = UnidadMedida.GetList(producto.EmpresaID).ToDictionary(um => um.ID, um => um.Abreviacion);
                almacenes = Almacen.GetList(producto.EmpresaID).ToDictionary(a => a.ID, a => a.Nombre);
                localidades = Localidad.GetList().ToDictionary(l => l.ID, a => a.Codigo);
                existencias = Existencia.GetExistenciaProducto(productoId);
                productosUltimoCosto = ExistenciaCosto.GetExistenciaCostoUltimo();

                inventario = new List<Inventario>();
                foreach (var existencia in existencias.GroupBy(e => new { e.AlmacenID, e.LocalidadID, e.UnidadMedidaID }))
                {
                    existenciaCostoKey = new Tuple<int, int, int>(
                            producto.ID,
                            existencia.Key.AlmacenID,
                            existencia.Key.UnidadMedidaID);

                    if (existencia.Sum(e => e.Cantidad) != 0)
                        inventario.Add(new Inventario
                        {
                            ProductoID = producto.ID,
                            ProductoCodigo = producto.Codigo,
                            ProductoNombre = producto.Nombre,
                            Cantidad = existencia.Sum(e => e.Cantidad),
                            UnidadMedidaID = existencia.Key.UnidadMedidaID,
                            UnidadMedida = unidadesMedida.ContainsKey(existencia.Key.UnidadMedidaID) ? unidadesMedida[existencia.Key.UnidadMedidaID] : "-",
                            AlmacenID = existencia.Key.AlmacenID,
                            Almacen = existencia.Key.AlmacenID != -1 && almacenes.ContainsKey(existencia.Key.AlmacenID) ? almacenes[existencia.Key.AlmacenID] : "-",
                            LocalidadID = existencia.Key.LocalidadID,
                            Localidad = existencia.Key.LocalidadID != -1 && localidades.ContainsKey(existencia.Key.LocalidadID) ? localidades[existencia.Key.LocalidadID] : "-",
                            ProductoMinimo = producto.Minimo,
                            ProductoMaximo = producto.Maximo,
                            ProductoCuenta = producto.Cuenta,
                            CostoUnitario = productosUltimoCosto.ContainsKey(existenciaCostoKey) ? productosUltimoCosto[existenciaCostoKey] : producto.CostoUnitario,
                            Moneda = producto.MonedaPrecioClave
                        });
                }

                return inventario;
            }
            public static List<ProductoBajoMinimo> GetProductosBajoMinimo(int empresaId)
            {
                double cantidad, enOrdenCompra;

                Tuple<int, int> existenciaKey, productoCantidadKey;
                Dictionary<int, Producto> productos;
                Dictionary<int, Proveedor> proveedores;
                Dictionary<int, string> unidadesMedida;
                Dictionary<Tuple<int, int>, double> productosPorRecibir;
                List<Existencia> existencias;

                List<ProductoBajoMinimo> productosBajoMinimo;

                productos = Producto.GetList(empresaId).Where(p => p.Minimo > 0 && p.Maximo > 0).ToDictionary(p => p.ID, p => p);
                proveedores = Proveedor.GetList(empresaId).ToDictionary(p => p.ID, p => p);
                unidadesMedida = UnidadMedida.GetList(empresaId).ToDictionary(um => um.ID, um => um.Abreviacion);
                productosPorRecibir = OrdenCompra.GetOrdenCompraDetallePorRecibir(empresaId)
                    .GroupBy(oc => new { oc.ProductoID, oc.UnidadMedidaID })
                    .ToDictionary(
                        oc => new Tuple<int, int>(oc.Key.ProductoID, oc.Key.UnidadMedidaID),
                        oc => oc.Sum(ocg => ocg.Cantidad - ocg.CantidadRecibida));
                existencias = Existencia.GetExistencias();

                var productosExistencias = existencias.GroupBy(e => new { e.ProductoID, e.UnidadMedidaID })
                    .ToDictionary(e => new Tuple<int, int>(e.Key.ProductoID, e.Key.UnidadMedidaID), e => e);

                productosBajoMinimo = new List<ProductoBajoMinimo>();
                foreach (Producto producto in productos.Values)
                {
                    existenciaKey = new Tuple<int, int>(producto.ID, producto.UnidadMedidaSalidaID);
                    productoCantidadKey = new Tuple<int, int>(producto.ID, producto.UnidadMedidaSalidaID);

                    cantidad = productosExistencias.ContainsKey(existenciaKey) ? productosExistencias[existenciaKey].Sum(e => e.Cantidad) : 0;
                    enOrdenCompra = productosPorRecibir.ContainsKey(productoCantidadKey) ? productosPorRecibir[productoCantidadKey] : 0;

                    if (cantidad < producto.Minimo)
                        productosBajoMinimo.Add(new ProductoBajoMinimo
                        {
                            ProductoID = producto.ID,
                            ProductoCodigo = producto.Codigo,
                            ProductoNombre = producto.Nombre,
                            UnidadMedidaID = producto.UnidadMedidaSalidaID,
                            UnidadMedida = unidadesMedida.ContainsKey(producto.UnidadMedidaSalidaID) ? unidadesMedida[producto.UnidadMedidaSalidaID] : "-",
                            Cantidad = cantidad,
                            Minimo = producto.Minimo,
                            Maximo = producto.Maximo,
                            EnOrden = enOrdenCompra,
                            Costo = producto.CostoUnitario
                        });
                }

                return productosBajoMinimo;
            }
            public static List<ProductoMovimiento> GetMaterialMovimientos(int empresaId, List<ExistenciaMovimiento> movimientos)
            {
                List<ProductoMovimiento> movimientosVista;
                Dictionary<int, string> almacenes, localidades, unidadesMedida;

                almacenes = Almacen.GetList(empresaId, false).ToDictionary(a => a.ID, a => a.Nombre);
                localidades = Localidad.GetList().ToDictionary(l => l.ID, l => l.Codigo);
                unidadesMedida = UnidadMedida.GetList(empresaId).ToDictionary(um => um.ID, um => um.Abreviacion);

                movimientosVista = new List<ProductoMovimiento>();
                foreach (ExistenciaMovimiento movimiento in movimientos)
                {
                    movimientosVista.Add(new ProductoMovimiento
                    {
                        Fecha = movimiento.Fecha,
                        Tipo = movimiento.TipoStr.ToString(),
                        Almacen = almacenes.ContainsKey(movimiento.Existencia.AlmacenID) ? almacenes[movimiento.Existencia.AlmacenID] : "",
                        Localidad = localidades.ContainsKey(movimiento.Existencia.LocalidadID) ? localidades[movimiento.Existencia.LocalidadID] : "",
                        Cantidad = movimiento.Cantidad,
                        UnidadMedida = unidadesMedida.ContainsKey(movimiento.Existencia.UnidadMedidaID) ? unidadesMedida[movimiento.Existencia.UnidadMedidaID] : "",
                        Origen = movimiento.Origen,
                        Referencia = movimiento.OrigenReferencia
                    });
                }

                return movimientosVista;
            }
            public static List<ConteoCiclicoVista> GetConteoCiclicoVista(List<ConteoCiclico> conteoCiclico)
            {
                Dictionary<int, string> usuarios;
                List<ConteoCiclicoVista> conteoCiclicoVista;

                usuarios = AppUser.GetList().ToDictionary(usr => usr.ID, a => a.Name);

                conteoCiclicoVista = new List<ConteoCiclicoVista>();
                foreach (ConteoCiclico conteo in conteoCiclico)
                {
                    conteoCiclicoVista.Add(new ConteoCiclicoVista
                    {
                        ID = conteo.ID,
                        Fecha = conteo.Fecha,
                        Numero = conteo.Numero,
                        CreadoPor = usuarios.ContainsKey(conteo.CreadoPorID) ? usuarios[conteo.CreadoPorID] : "-",
                        Capturado = conteo.Capturado,
                        Completado = conteo.Completado,
                        FechaCompletado = conteo.FechaCompletado,
                        Cancelado = conteo.Cancelado
                    });
                }

                return conteoCiclicoVista;
            }
            public static List<ConteoCiclicoRegistroVista> GetConteoCiclicoRegistroVista(int empresaId, List<ConteoCiclicoRegistro> registros)
            {
                Dictionary<int, string> localidades, unidadesMedida;
                Dictionary<int, Producto> productos;
                List<ConteoCiclicoRegistroVista> registrosVista;

                localidades = Localidad.GetList().ToDictionary(l => l.ID, a => a.Codigo);
                unidadesMedida = UnidadMedida.GetList(empresaId).ToDictionary(um => um.ID, um => um.Abreviacion);
                productos = Producto.GetList(empresaId).ToDictionary(p => p.ID, p => p);

                registrosVista = new List<ConteoCiclicoRegistroVista>();
                foreach (ConteoCiclicoRegistro registro in registros)
                {
                    if (productos.ContainsKey(registro.ProductoID))
                        registrosVista.Add(new ConteoCiclicoRegistroVista
                        {
                            ID = registro.ID,
                            AlmacenID = registro.AlmacenID,
                            LocalidadID = registro.LocalidadID,
                            LocalidadCodigo = localidades.ContainsKey(registro.LocalidadID) ? localidades[registro.LocalidadID] : "",
                            ProductoID = registro.ProductoID,
                            ProductoCodigo = productos.ContainsKey(registro.ProductoID) ? productos[registro.ProductoID].Codigo : "",
                            ProductoNombre = productos.ContainsKey(registro.ProductoID) ? productos[registro.ProductoID].Nombre : "",
                            UnidadMedidaID = registro.UnidadMedidaID,
                            UnidadMedidaAbreviacion = unidadesMedida.ContainsKey(registro.UnidadMedidaID) ? unidadesMedida[registro.UnidadMedidaID] : "",
                            CantidadActual = registro.CantidadActual,
                            CantidadNueva = registro.CantidadNueva,
                            Capturado = registro.Capturado
                        });
                }

                return registrosVista.OrderBy(r => r.LocalidadCodigo).ToList();
            }
            public static List<HistorialCosto> GetProductoHistorialCostos(int productoId, bool soloConExistencia)
            {
                Producto producto;
                Existencia existencia;
                Dictionary<int, string> almacenes, monedas, unidadesMedida;
                Dictionary<int, Existencia> productoExistencias;
                List<ExistenciaCosto> existenciaCostos;
                List<HistorialCosto> historialCostos;

                producto = new Producto(productoId);
                almacenes = Almacen.GetList(producto.EmpresaID).ToDictionary(al => al.ID, al => al.Nombre);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);
                unidadesMedida = UnidadMedida.GetList(producto.EmpresaID).ToDictionary(um => um.ID, um => um.Abreviacion);
                productoExistencias = Existencia.GetExistenciaProducto(productoId).ToDictionary(exi => exi.ID, exi => exi);
                existenciaCostos = ExistenciaCosto.GetListByProductoID(productoId, soloConExistencia: soloConExistencia).OrderByDescending(hist => hist.Fecha).ToList();

                historialCostos = new List<HistorialCosto>();
                foreach (ExistenciaCosto existenciaCosto in existenciaCostos)
                {
                    existencia = productoExistencias.ContainsKey(existenciaCosto.ExistenciaID) ? productoExistencias[existenciaCosto.ExistenciaID] : null;
                    historialCostos.Add(new HistorialCosto
                    {
                        ExistenciaCostoID = existenciaCosto.ID,
                        Fecha = existenciaCosto.Fecha,
                        ProductoID = productoId,
                        ProductoCodigo = producto.Codigo,
                        ProductoNombre = producto.Nombre,
                        AlmacenID = existencia != null ? existencia.AlmacenID : -1,
                        Almacen = existencia != null && almacenes.ContainsKey(existencia.AlmacenID) ? almacenes[existencia.AlmacenID] : null,
                        Costo = existenciaCosto.Costo,
                        MonedaID = existenciaCosto.MonedaID,
                        MonedaClave = monedas.ContainsKey(existenciaCosto.MonedaID) ? monedas[existenciaCosto.MonedaID] : null,
                        Cantidad = existenciaCosto.Cantidad,
                        UnidadMedidaID = existencia != null ? existencia.UnidadMedidaID : -1,
                        UnidadMedida = existencia != null && unidadesMedida.ContainsKey(existencia.UnidadMedidaID) ? unidadesMedida[existencia.UnidadMedidaID] : "-",
                    });
                }

                return historialCostos;
            }
            public static List<HistorialCosto> GetProductoHistorialEntradas(int productoId, bool soloConExistencia)
            {
                Producto producto;
                Existencia existencia;
                Dictionary<int, string> almacenes, monedas, unidadesMedida;
                Dictionary<int, Existencia> productoExistencias;
                List<EntradaDetalle> entradaDetalles;
                List<HistorialCosto> historialCostos;

                producto = new Producto(productoId);
                almacenes = Almacen.GetList(producto.EmpresaID).ToDictionary(al => al.ID, al => al.Nombre);
                monedas = Moneda.GetList().ToDictionary(mon => mon.ID, mon => mon.Clave);
                unidadesMedida = UnidadMedida.GetList(producto.EmpresaID).ToDictionary(um => um.ID, um => um.Abreviacion);
                productoExistencias = Existencia.GetExistenciaProducto(productoId).ToDictionary(exi => exi.ID, exi => exi);
                entradaDetalles = Entrada.GetEntradasByProductoID(productoId).ToList();

                historialCostos = new List<HistorialCosto>();
                foreach (EntradaDetalle existenciaCosto in entradaDetalles)
                {
                    existencia = productoExistencias.ContainsKey(existenciaCosto.ExistenciaID) ? productoExistencias[existenciaCosto.ExistenciaID] : null;
                    historialCostos.Add(new HistorialCosto
                    {
                        ExistenciaCostoID = existenciaCosto.ID,
                        Fecha = existenciaCosto.Entrada.Fecha,
                        ProductoID = productoId,
                        ProductoCodigo = producto.Codigo,
                        ProductoNombre = producto.Nombre,
                        AlmacenID = existencia != null ? existencia.AlmacenID : -1,
                        Almacen = existencia != null && almacenes.ContainsKey(existencia.AlmacenID) ? almacenes[existencia.AlmacenID] : null,
                        Costo = existenciaCosto.Costo,
                        MonedaID = existenciaCosto.MonedaID,
                        MonedaClave = monedas.ContainsKey(existenciaCosto.MonedaID) ? monedas[existenciaCosto.MonedaID] : null,
                        Cantidad = existenciaCosto.Cantidad,
                        UnidadMedidaID = existencia != null ? existencia.UnidadMedidaID : -1,
                        UnidadMedida = existencia != null && unidadesMedida.ContainsKey(existencia.UnidadMedidaID) ? unidadesMedida[existencia.UnidadMedidaID] : "-",
                    });
                }

                return historialCostos;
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
                public string Descripcion { get; set; }
                public string OrdenCompra { get; set; }
                public string Vendedor { get; set; }
                public double Costo { get; set; }
                public double Ganancia { get; set; }
                public double GananciaPorc => 1 - (Costo / Subtotal);
                public bool PagoPorVencer { get; set; }
                public bool PagoVencido { get; set; }
                public bool Pagada { get; set; }
                public string EstatusPago { get; set; }
                public bool AplicarInventario { get; set; }
                public bool InventarioProcesado { get; set; }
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
                        Descripcion = factura.Descripcion,
                        OrdenCompra = factura.OrdenCompraFolio,
                        Vendedor = factura.VendedorNombre,
                        Costo = factura.Costo,
                        Ganancia = factura.Ganancia,
                        PagoPorVencer = !factura.Cancelado && factura.Timbrado && !factura.Pagada && fechaProgramarPago < DateTime.Today.AddDays(diasNotVencimiento + 1),
                        PagoVencido = !factura.Cancelado && factura.Timbrado && !factura.Pagada && fechaProgramarPago < DateTime.Today,
                        Pagada = factura.Pagada,
                        EstatusPago = factura.EstatusPago,
                        AplicarInventario = factura.AplicarInventario,
                        InventarioProcesado = factura.InventarioProcesado,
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

            public static List<HistorialVentaFacturaVista> GetReporteHistorialVentas(int empresaId, DateTime fechaI, DateTime fechaF,
                string sortBy = null, string buscar = null, int filtroClienteId = -1, int filtroFacturaId = -1, string filtroOrdenCompraFolio = null)
            {
                bool first;
                double venta, inversion, cantidad;
                List<Factura> facturas;
                Dictionary<int, string> clientes;
                Dictionary<int, Producto> productos;
                List<Gasto> gastos;
                List<HistorialVentaFacturaVista> reporteVentasFacturas;
                List<HistorialVentaVista> reporteVentas;
                List<HistorialCostos> costosUnitarios;
                HistorialVentaFacturaVista historialFactura;
                HistorialVentaVista historial;
                HistorialCostos costoUnitario;
                Producto producto;

                // Obtener factruras para el reporte
                facturas = Factura.GetFacturasEmitidas(empresaId)
                    .Where(f => f.Fecha >= fechaI && f.Fecha < fechaF && 
                        (f.Timbrado || f.InventarioParcial || f.InventarioProcesado) && !f.Cancelado)
                        .ToList();
                // Obtener catalogos de clientes y productos
                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte.Nombre);
                productos = Producto.GetList(empresaId, false).ToDictionary(prd => prd.ID, prd => prd);

                reporteVentasFacturas = new List<HistorialVentaFacturaVista>();
                
                // Buscar en todas las facturas
                foreach (Factura factura in facturas)
                {
                    reporteVentas = new List<HistorialVentaVista>();
                    costosUnitarios = new List<HistorialCostos>();
                    first = true;

                    // Buscar por detalle de factura
                    foreach (FacturaDetalle detalle in factura.FacturaDetalle.Where(dtl => !dtl.Producto.NotSet).OrderBy(dtl => dtl.ProductoID))
                    {
                        // Buscar producto
                        if (productos.ContainsKey(detalle.ProductoID))
                            producto = productos[detalle.ProductoID];
                        else
                            producto = null;

                        // Leer el total por detalle
                        venta = detalle.Total;

                        // Obtener los gastos relacionados al detalle
                        gastos = Gasto.GetFacturaDetalleGastos(detalle.ID);
                        if (!gastos.Any())
                            gastos.Add(new Gasto());

                        // Calcular la inversión segun los gastos encontrados
                        inversion = 0;
                        foreach (Gasto detalleGasto in gastos.OrderBy(gst => gst.CostoUnitario))
                        {
                            inversion +=
                                detalleGasto.MonedaID == factura.MonedaID ?
                                detalleGasto.Subtotal :
                                detalleGasto.Subtotal * detalleGasto.TipoCambio / factura.TipoCambio;
                            cantidad = detalleGasto.Cantidad;

                            // Obtener los costos unitarios utilizados por detalle
                            if (costosUnitarios.Any(cu => cu.ProductoID == detalle.ProductoID && cu.CostoUnitario == detalleGasto.CostoUnitario))
                            {
                                costoUnitario = costosUnitarios.First(cu => cu.ProductoID == detalle.ProductoID && cu.CostoUnitario == detalleGasto.CostoUnitario);
                                cantidad += costoUnitario.Cantidad;

                                costosUnitarios.Remove(costoUnitario);
                            }

                            if (detalleGasto.CostoUnitario > 0)
                            {
                                costoUnitario = new HistorialCostos
                                {
                                    ProductoID = detalle.ProductoID,
                                    CostoUnitario = detalleGasto.CostoUnitario,
                                    Cantidad = cantidad
                                };

                                costosUnitarios.Add(costoUnitario);
                            }
                        }

                        // Buscar si ya existe historial agregado por factura para el producto,
                        // si ya existe, sumar cantidades y agregar uno nuevo actualizado
                        if (reporteVentas.Any(rep => rep.ProductoID == detalle.ProductoID))
                        {
                            historial = reporteVentas.First(rep => rep.ProductoID == detalle.ProductoID);
                            venta += historial.Venta;
                            inversion += historial.Inversion;
                            first = historial.First;

                            reporteVentas.Remove(historial);
                        }

                        historial = new HistorialVentaVista
                        {
                            FacturaID = factura.ID,
                            ProductoID = detalle.ProductoID,
                            GastoID = -1,
                            Fecha = factura.Fecha,
                            NumParte = producto != null ? producto.Codigo : detalle.Codigo,
                            Factura = factura.SerieNumero,
                            Descripcion = producto != null ? producto.Nombre : detalle.Concepto,
                            Cliente = clientes.ContainsKey(factura.ClienteID) ? clientes[factura.ClienteID] : "",
                            OrdenCompra = !string.IsNullOrEmpty(detalle.OrdenCompra) ? detalle.OrdenCompra : factura.OrdenCompraFolio,
                            Venta = venta,
                            Inversion = inversion,
                            CostosUnitarios = costosUnitarios.Where(cu => cu.ProductoID == detalle.ProductoID).ToList(),
                            First = first,
                            EsGasto = false
                        };

                        first = false;

                        reporteVentas.Add(historial);
                    }

                    // Buscar gastos que no estan en detalle de factura
                    foreach (Gasto gasto in Gasto.GetFacturaGastos(factura.ID).Where(gst => gst.FacturaDetalleID == -1))
                    {
                        // Buscar producto
                        producto = null;
                        if (productos.ContainsKey(gasto.ProductoID))
                            producto = productos[gasto.ProductoID];

                        // Calcular la inversión segun el gasto
                        inversion =
                                gasto.MonedaID == factura.MonedaID ?
                                gasto.Subtotal :
                                gasto.Subtotal * gasto.TipoCambio / factura.TipoCambio;

                        // Buscar si ya existe historial agregado por factura para el producto,
                        // si ya existe, sumar cantidades y agregar uno nuevo actualizado
                        if (reporteVentas.Any(rep => rep.EsGasto && rep.ProductoID != -1 && rep.ProductoID == gasto.ProductoID))
                        {
                            historial = reporteVentas.First(rep => rep.EsGasto && rep.ProductoID != -1 && rep.ProductoID == gasto.ProductoID);
                            inversion += historial.Inversion;
                            first = historial.First;

                            reporteVentas.Remove(historial);
                        }

                        historial = new HistorialVentaVista
                        {
                            FacturaID = factura.ID,
                            ProductoID = gasto.ProductoID,
                            GastoID = producto == null ? gasto.ID : -1,
                            Fecha = factura.Fecha,
                            NumParte = producto != null ? producto.Codigo : !string.IsNullOrEmpty(gasto.ProductoCodigo) ? gasto.ProductoCodigo : "-",
                            Factura = factura.SerieNumero,
                            Descripcion = gasto.Concepto,
                            Cliente = clientes.ContainsKey(factura.ClienteID) ? clientes[factura.ClienteID] : "",
                            OrdenCompra = gasto.OrdenCompraFolio,
                            Inversion = inversion,
                            CostosUnitarios = new List<HistorialCostos>(),
                            EsGasto = true
                        };

                        reporteVentas.Add(historial);
                    }

                    historialFactura = new HistorialVentaFacturaVista
                    {
                        FacturaID = factura.ID,
                        ClienteID = factura.ClienteID,
                        Fecha = factura.Fecha,
                        Factura = factura.SerieNumero,
                        VentaTotal = reporteVentas.Sum(rp => rp.Venta),
                        InversionTotal = reporteVentas.Sum(rp => rp.Inversion),
                        Detalle = reporteVentas
                    };
                    reporteVentasFacturas.Add(historialFactura);
                }

                if (filtroClienteId != -1)
                    reporteVentasFacturas = reporteVentasFacturas.Where(rep => rep.ClienteID == filtroClienteId).ToList();
                if (filtroFacturaId != -1)
                    reporteVentasFacturas = reporteVentasFacturas.Where(rep => rep.FacturaID == filtroFacturaId).ToList();
                if (!string.IsNullOrWhiteSpace(filtroOrdenCompraFolio))
                    reporteVentasFacturas = reporteVentasFacturas.Where(rep =>
                        rep.Detalle != null && rep.Detalle.Any(dtl => filtroOrdenCompraFolio.ToLower().Trim() == dtl.OrdenCompra?.ToLower().Trim())).ToList();
                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    buscar = buscar.ToLower();
                    reporteVentasFacturas = reporteVentasFacturas.Where(rep =>
                        rep.Detalle != null && rep.Detalle.Any(dtl =>
                            (dtl.Factura ?? "").ToLower().Contains(buscar) ||
                            (dtl.Cliente ?? "").ToLower().Contains(buscar) ||
                            (dtl.NumParte ?? "").ToLower().Contains(buscar) ||
                            (dtl.Descripcion ?? "").ToLower().Contains(buscar) ||
                            (dtl.OrdenCompra ?? "").ToLower().Contains(buscar)))
                        .ToList();
                }


                switch (sortBy)
                {
                    case "Fecha": reporteVentasFacturas = reporteVentasFacturas.OrderBy(rep => rep.Fecha).ToList(); break;
                    case "Factura": reporteVentasFacturas = reporteVentasFacturas.OrderBy(rep => rep.Factura).ToList(); break;

                    case "FechaD": reporteVentasFacturas = reporteVentasFacturas.OrderByDescending(rep => rep.Fecha).ToList(); break;
                    case "FacturaD": reporteVentasFacturas = reporteVentasFacturas.OrderByDescending(rep => rep.Factura).ToList(); break;
                }

                if (sortBy == null)
                    reporteVentasFacturas = reporteVentasFacturas.OrderByDescending(rep => rep.Fecha).ThenBy(rep => rep.Factura).ToList();

                return reporteVentasFacturas;
            }

            public static List<OrdenesCompraVista> GetReporteOrdenesCompra(int empresaId)
            {
                string numOrdenesCompraRelacionadas, numFacturasRelacionadas, numFacturasProveedor;
                double factProvSubtotal, factProvTotal;
                Cliente cliente;
                Dictionary<int, string> monedas;
                Dictionary<int, Cliente> clientes;
                List<OrdenCompra> ordenesCompraClientes;
                Dictionary<int, List<OrdenCompra>> ordenesCompraProveedores;
                List<OrdenesCompraVista> reporteOrdenesCompra;
                Dictionary<int, List<Factura>> facturas;
                Dictionary<int, List<OrdenCompraFactura>> facturasProveedor;

                monedas = Moneda.GetList(incluirMonedaXXX: true).ToDictionary(mon => mon.ID, mon => mon.Clave);
                clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);

                ordenesCompraClientes = OrdenCompra.GetListRecibidos(empresaId);
                ordenesCompraProveedores = OrdenCompra.GetListEmitidos(empresaId)
                    .Where(ocp => ocp.Guardado && ocp.OrdenCompraRelacionadaID != -1)
                    .GroupBy(ocp => ocp.OrdenCompraRelacionadaID)
                    .ToDictionary(ocp => ocp.Key, fac => fac.ToList());

                facturas = Factura.GetFacturasEmitidas(empresaId)
                    .Where(fac => fac.Timbrado)
                    .GroupBy(fac => fac.OrdenCompraID)
                    .ToDictionary(fac => fac.Key, ocp => ocp.ToList());
                facturasProveedor = OrdenCompraFactura.GetListAll(empresaId)
                    .GroupBy(fac => fac.OrdenCompraID)
                    .ToDictionary(fac => fac.Key, fac => fac.ToList());

                reporteOrdenesCompra = new List<OrdenesCompraVista>();
                foreach (OrdenCompra ordenCompra in ordenesCompraClientes)
                {
                    // Obtener el cliente de la orden de compra del cliente
                    cliente = clientes.ContainsKey(ordenCompra.ClienteID) ? clientes[ordenCompra.ClienteID] : null;

                    // Obtener las facturas emitidas relacionadas a la orden de compra del cliente
                    numFacturasRelacionadas = facturas.ContainsKey(ordenCompra.ID)
                            ? string.Join(", ", facturas[ordenCompra.ID].Select(fac => fac.SerieNumero))
                            : null;

                    // Obtener ordenes de compra y facturas de proveedor relacionadas
                    // a la orden de compra del cliente
                    numOrdenesCompraRelacionadas = null;
                    numFacturasProveedor = null;
                    factProvTotal = 0;
                    factProvSubtotal = 0;
                    if (ordenesCompraProveedores.ContainsKey(ordenCompra.ID))
                    {
                        numOrdenesCompraRelacionadas = string.Join(", ", ordenesCompraProveedores[ordenCompra.ID].Select(ocp => ocp.Folio));

                        // Obtener las facturas de proveedor relacionadas con todas las
                        // ordenes de compra de proveedor
                        foreach (OrdenCompra ordenCompraProveedor in ordenesCompraProveedores[ordenCompra.ID])
                        {
                            if (facturasProveedor.ContainsKey(ordenCompraProveedor.ID))
                            {
                                if (!string.IsNullOrEmpty(numFacturasProveedor))
                                    numFacturasProveedor += ", ";

                                numFacturasProveedor += string.Join(", ", facturasProveedor[ordenCompraProveedor.ID].Select(fac => fac.FacturaNumero));
                                factProvSubtotal += Moneda.ConvertirTipoCambio(facturasProveedor[ordenCompraProveedor.ID].Sum(fac => fac.Total / (1 + ordenCompraProveedor.ImpuestoPorc)),
                                    monedas.ContainsKey(ordenCompraProveedor.MonedaID) ? monedas[ordenCompraProveedor.MonedaID] : null,
                                    monedas.ContainsKey(ordenCompra.MonedaID) ? monedas[ordenCompra.MonedaID] : null,
                                    ordenCompraProveedor.TipoCambio, ordenCompra.TipoCambio);
                                factProvTotal += Moneda.ConvertirTipoCambio(facturasProveedor[ordenCompraProveedor.ID].Sum(fac => fac.Total),
                                    monedas.ContainsKey(ordenCompraProveedor.MonedaID) ? monedas[ordenCompraProveedor.MonedaID] : null,
                                    monedas.ContainsKey(ordenCompra.MonedaID) ? monedas[ordenCompra.MonedaID] : null,
                                    ordenCompraProveedor.TipoCambio, ordenCompra.TipoCambio);
                            }
                        }
                    }

                    // Llenar reporte
                    reporteOrdenesCompra.Add(new OrdenesCompraVista
                    {
                        OrdenCompraID = ordenCompra.ID,
                        OrdenCompraNumero = ordenCompra.Folio,
                        OrdenCompraFecha = ordenCompra.Fecha,
                        OrdenCompraTerminosPago = ordenCompra.TerminosPago,
                        OrdenCompraSubtotal = ordenCompra.Subtotal,
                        OrdenCompraImpuesto = ordenCompra.Impuesto,
                        OrdenCompraTotal = ordenCompra.Total,
                        OrdenCompraMoneda = monedas.ContainsKey(ordenCompra.MonedaID) ? monedas[ordenCompra.MonedaID] : null,
                        OrdenCompraTipoCambio = ordenCompra.TipoCambio,
                        OrdenCompraClienteID = cliente == null ? -1 : cliente.ID,
                        OrdenCompraCliente = cliente?.Nombre,
                        OrdenCompraClienteCiudad = cliente?.Direccion.Ciudad,
                        OrdenCompraClienteEstado = cliente?.Direccion.Estado,
                        OrdenCompraRelacionadaNumero = numOrdenesCompraRelacionadas ?? "-",
                        FacturasCliente = numFacturasRelacionadas ?? "-",
                        FacturasProveedor = numFacturasProveedor ?? "-",
                        FacturasProveedorSubtotal = factProvSubtotal,
                        FacturasProveedorTotal = factProvTotal
                    });
                }

                return reporteOrdenesCompra;
            }
        }
    }
}