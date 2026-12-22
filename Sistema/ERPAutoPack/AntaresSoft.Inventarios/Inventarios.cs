using AntaresSoft.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace AntaresSoft
{
    public static class ASInventarios
    {
        public enum TipoMovimientoExistencia { Crear, Entrada, Salida, Movimiento }

        private static IExistencia ProcesarEntrada(IProducto producto, IAlmacen almacen, ILocalidad localidad, double cantidad, int unidadMedidaId,
            string origen, string origenReferencia, string modificadoPorUsername)
        {
            IExistencia existencia;

            if (producto == null)
                throw new ASException("ASInventarios.ProcesarEntrada: No se ha especificado un producto para procesar la entrada");
            else if (almacen == null && localidad == null)
                throw new ASException("ASInventarios.ProcesarEntrada: No se ha especifiado un almacén o localidad para procesar la entrada");

            // Obtener Existencia del producto
            existencia = producto.GetExistencias(almacen, localidad).OrderByDescending(ex => ex.FechaCreado).FirstOrDefault(ex => ex.UnidadMedidaID == unidadMedidaId);

            // Crear Existencia si no existe
            if (existencia == null)
                existencia = CrearExistencia(producto, almacen, localidad, unidadMedidaId, origen, origenReferencia, modificadoPorUsername);

            // Actualizar cantidad de existencia
            existencia.Cantidad += cantidad;
            existencia.Save();

            // Agregar historial de existencia
            existencia.AddMovimiento(TipoMovimientoExistencia.Entrada, origen, origenReferencia, cantidad, modificadoPorUsername);

            return existencia;
        }

        public static IExistencia ProcesarEntrada(IProducto producto, IAlmacen almacen, double cantidad, int unidadMedidaId,
            string origen, string origenReferencia, string modificadoPorUsername) =>
            ProcesarEntrada(producto, almacen, null, cantidad, unidadMedidaId, origen, origenReferencia, modificadoPorUsername);
        public static IExistencia ProcesarEntrada(IProducto producto, ILocalidad localidad, double cantidad, int unidadMedidaId,
            string origen, string origenReferencia, string modificadoPorUsername) =>
            ProcesarEntrada(producto, null, localidad, cantidad, unidadMedidaId, origen, origenReferencia, modificadoPorUsername);

        private static void ProcesarSalida(IProducto producto, IAlmacen almacen, ILocalidad localidad, double cantidad, int unidadMedidaId,
            string origen, string origenReferencia, string modificadoPorUsername)
        {
            double cantidadTotal, cantidadSalida;
            List<IExistencia> existencias;

            if (producto == null)
                throw new ASException("ASInventarios.ProcesarSalida: No se ha especificado un producto para procesar la salida");
            else if (almacen == null && localidad == null)
                throw new ASException("ASInventarios.ProcesarSalida: No se ha especifiado un almacén o localidad para procesar la salida");

            // Obtener Almacen cuando se especifica una Localidad
            if (localidad != null)
                almacen = localidad.Almacen;

            // Obtener Existencia del producto
            if (almacen.FIFO)
                existencias = producto.GetExistencias(almacen, localidad).Where(ex => ex.Cantidad > 0 && ex.UnidadMedidaID == unidadMedidaId).OrderBy(ex => ex.FechaCreado).ToList();
            else
                existencias = producto.GetExistencias(almacen, localidad).Where(ex => ex.Cantidad > 0 && ex.UnidadMedidaID == unidadMedidaId).OrderByDescending(ex => ex.FechaCreado).ToList();

            // Procesar la cantidad de salida en las existencias encontradas
            cantidadTotal = cantidad;
            foreach (IExistencia existencia in existencias)
            {
                if (existencia.Cantidad >= cantidadTotal)
                    cantidadSalida = cantidadTotal;
                else
                    cantidadSalida = existencia.Cantidad;

                // Actualizar cantidad de existencia
                existencia.Cantidad -= cantidadSalida;
                existencia.Save();

                cantidadTotal -= cantidadSalida;

                // Agregar historial de existencia
                existencia.AddMovimiento(TipoMovimientoExistencia.Salida, origen, origenReferencia, cantidadSalida, modificadoPorUsername);

                if (cantidadTotal <= 0)
                    break;
            }

            // Ajuste cuando se procesa cantidad mayor a la existente
            if (cantidadTotal > 0)
            {
                IExistencia existencia;
                if (existencias.Any())
                    existencia = existencias.Last();
                else
                    existencia = CrearExistencia(producto, almacen, localidad, unidadMedidaId, origen, origenReferencia, modificadoPorUsername);

                existencia.Cantidad -= cantidadTotal;
                existencia.Save();
            }
        }

        public static void ProcesarSalida(IProducto producto, IAlmacen almacen, double cantidad, int unidadMedidaId,
            string origen, string origenReferencia, string modificadoPorUsername) =>
            ProcesarSalida(producto, almacen, null, cantidad, unidadMedidaId, origen, origenReferencia, modificadoPorUsername);
        public static void ProcesarSalida(IProducto producto, ILocalidad localidad, double cantidad, int unidadMedidaId,
            string origen, string origenReferencia, string modificadoPorUsername) =>
            ProcesarSalida(producto, null, localidad, cantidad, unidadMedidaId, origen, origenReferencia, modificadoPorUsername);

        public static IExistencia CrearExistencia(IProducto producto, IAlmacen almacen, ILocalidad localidad, int unidadMedidaId,
            string origen, string origenReferencia, string modificadoPorUsername)
        {
            IExistencia existencia;

            if (localidad == null)
                existencia = producto.AddExistencia(almacen, unidadMedidaId);
            else
                existencia = producto.AddExistencia(localidad, unidadMedidaId);
            existencia.AddMovimiento(TipoMovimientoExistencia.Crear, origen, origenReferencia, 0, modificadoPorUsername);

            return existencia;
        }

        public static double GetCantidadEnExistencia(IProducto producto, IAlmacen almacen, ILocalidad localidad, int unidadMedidaId) =>
            producto.GetExistencias(almacen, localidad).Where(ex => ex.UnidadMedidaID == unidadMedidaId).Sum(ex => ex.Cantidad);
        public static List<IExistencia> GetSortedExistencias(IProducto producto, IAlmacen almacen, ILocalidad localidad, int unidadMedidaId)
        {
            List<IExistencia> existencias;

            if (almacen.FIFO)
                existencias = producto.GetExistencias(almacen, localidad).Where(ex => ex.Cantidad > 0 && ex.UnidadMedidaID == unidadMedidaId).OrderBy(ex => ex.FechaCreado).ToList();
            else
                existencias = producto.GetExistencias(almacen, localidad).Where(ex => ex.Cantidad > 0 && ex.UnidadMedidaID == unidadMedidaId).OrderByDescending(ex => ex.FechaCreado).ToList();

            return existencias;
        }

        public static bool ValidarExistencia(IProducto producto, IAlmacen almacen, double cantidad, int unidadMedidaId)
        {
            if (!almacen.Estructurado || !producto.Estructurado)
                return GetCantidadEnExistencia(producto, almacen, null, unidadMedidaId) >= cantidad;
            //else
            //    foreach (ProductoEstructurado productoHijo in producto.ProductosHijo)
            //        if (GetExistencias(productoHijo.ProductoID, almacen_id) < cantidad * productoHijo.Cantidad)
            return false;
            //return true;
        }
        public static bool ValidarExistencia(IProducto producto, ILocalidad localidad, double cantidad, int unidadMedidaId)
        {
            IAlmacen almacen;

            almacen = localidad.Almacen;
            if (!almacen.Estructurado || !producto.Estructurado)
                return GetCantidadEnExistencia(producto, null, localidad, unidadMedidaId) >= cantidad;
            //else
            //    foreach (ProductoEstructurado productoHijo in producto.ProductosHijo)
            //        if (GetExistencias(productoHijo.ProductoID, almacen_id) < cantidad * productoHijo.Cantidad)
            return false;
            //return true;
        }

        public static void AddAjuste(IProducto producto, IAlmacen almacen, double cantidad, int unidadMedidaId, string modificadoPorUsername)
        {
            double existencia, cantidadAjuste;

            // Obtener existencia actual
            existencia = GetCantidadEnExistencia(producto, almacen, null, unidadMedidaId);

            cantidadAjuste = existencia > cantidad ? existencia - cantidad : cantidad - existencia;
            // No hay ajuste
            if (existencia == cantidad)
                return;
            // Existencia menor, realizar entrada
            else if (existencia < cantidad)
                ProcesarEntrada(producto, almacen, cantidadAjuste, unidadMedidaId, "Ajuste", null, modificadoPorUsername);
            // Existencia mayor, realizar salida
            else
                ProcesarSalida(producto, almacen, cantidadAjuste, unidadMedidaId, "Ajuste", null, modificadoPorUsername);
        }
        public static void AddAjuste(IProducto producto, ILocalidad localidad, double cantidad, int unidadMedidaId, string modificadoPorUsername)
        {
            double existencia, cantidadAjuste;

            // Obtener existencia actual
            existencia = GetCantidadEnExistencia(producto, null, localidad, unidadMedidaId);

            cantidadAjuste = existencia > cantidad ? existencia - cantidad : cantidad - existencia;
            // No hay ajuste
            if (existencia == cantidad)
                return;
            // Existencia menor, realizar entrada
            else if (existencia < cantidad)
                ProcesarEntrada(producto, localidad, cantidadAjuste, unidadMedidaId, "Ajuste", null, modificadoPorUsername);
            // Existencia mayor, realizar salida
            else
                ProcesarSalida(producto, localidad, cantidadAjuste, unidadMedidaId, "Ajuste", null, modificadoPorUsername);
        }

        public static void MoverEntreLocalidades(IProducto producto, ILocalidad localidadOrigen, ILocalidad localidadDestino,
            double cantidad, int unidadMedidaId, string modificadoPorUsername)
        {
            double existencia;

            // Obtener existencia actual
            existencia = GetCantidadEnExistencia(producto, null, localidadOrigen, unidadMedidaId);

            if (existencia < cantidad)
                throw new ASSafeMessageException("No hay existencia suficiente en la localidad origen para realizar la operación");

            // Salida de localidad origen
            ProcesarSalida(producto, localidadOrigen, cantidad, unidadMedidaId, "Movimiento (Sal)", null, modificadoPorUsername);

            // Entrada a localidad destino
            ProcesarEntrada(producto, localidadDestino, cantidad, unidadMedidaId, "Movimiemto (Ent)", null, modificadoPorUsername);
        }
    }
}
