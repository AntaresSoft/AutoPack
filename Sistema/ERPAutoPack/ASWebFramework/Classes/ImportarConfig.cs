using AntaresSoft;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ASWebFramework
{
    public partial class Importar
    {
        #region Enumerators
        public enum TiposImportacion { Inventario, ConteoCiclico }
        #endregion

        // Configuración para cada tipo de importación
        private static ImportacionInfo GetImportacionInfo(TiposImportacion tipo)
        {
            ImportacionInfo impInfo;

            switch (tipo)
            {
                case TiposImportacion.Inventario:
                    impInfo = new ImportacionInfo
                    {
                        Tipo = tipo,
                        Titulo = "Inventario",
                        TemplateName = "InventarioTemplate.xlsx",
                        Importar = ImportarInventario
                    };
                    break;
                case TiposImportacion.ConteoCiclico:
                    impInfo = new ImportacionInfo
                    {
                        Tipo = tipo,
                        Titulo = "Conteo Cíclico",
                        TemplateName = null,
                        Importar = ImportarConteoCiclico
                    };
                    break;
                default:
                    impInfo = new ImportacionInfo();
                    break;
            }

            return impInfo;
        }

        #region FuncionesImportacion
        private static ImportarResponse ImportarInventario(List<ImportacionRegistro> registros, ImportarResponse response)
        {
            int row;
            bool errorEncontrado;

            int toolcrib_id, localidad_id;
            string getProductoCodigo, getLocalidad;
            double getExistencia;

            Producto producto;
            Localidad localidad;
            Dictionary<string, Producto> productos;
            Dictionary<string, int> localidades;
            Dictionary<int, Tuple<Producto, Dictionary<int, double>>> setEntradas;
            Dictionary<int, int> productosIdImportados, localidadesBloqueadas;

            Entrada entrada;
            EntradaDetalle entradaDetalle;
            Salida salida;
            SalidaDetalle salidaDetalle;

            try
            {
                toolcrib_id = Helper.AlmacenesIDs.Principal;
                if (toolcrib_id == -1)
                    throw new ASSafeMessageException("Almacen \"Toolcrib\" no encontrado.<br /><br />Agrega el almacén para poder importar el inventario");
                productos = Producto.GetList(EmpresaInfo.EmpresaID, false).ToDictionary(p => p.Codigo.ToLower(), p => p);
                localidades = Localidad.GetListByAlmacen(toolcrib_id).ToDictionary(l => l.Codigo.ToLower(), l => l.ID);
                localidadesBloqueadas = ConteoCiclico.GetLocalidadesBloqueadas().ToDictionary(l => l.ID, l => l.ID);
            }
            catch (Exception e)
            {
                response.SetError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al importar inventario"));
                return response;
            }

            // Preparar entradas
            errorEncontrado = false;
            setEntradas = new Dictionary<int, Tuple<Producto, Dictionary<int, double>>>();
            productosIdImportados = new Dictionary<int, int>();
            row = 0;
            foreach (ImportacionRegistro registro in registros)
            {
                row++;
                try
                {
                    // Validar template
                    if (registro.Valores.Count < 3)
                        throw new ASSafeMessageException("Renglón inválido, no contiene el número de columnas correcto. Favor de verificar");
                    // Validar encabezado de la plantilla
                    if (row == 1 && (
                        Convert.ToString(registro.Valores[0]) != "NumeroParte" ||
                        Convert.ToString(registro.Valores[1]) != "Localidad" ||
                        Convert.ToString(registro.Valores[2]) != "Existencia"))
                    {
                        response.SetError("La plantilla utilizada no es la correcta. Favor de utilizar la plantilla proporcionada por el sistema y no modificar los encabezados");
                        return response;
                    }
                    else if (row > 1)
                    {
                        // Leer datos por columna y validar
                        getProductoCodigo = Convert.ToString(registro.Valores[0]).Trim();
                        getLocalidad = Convert.ToString(registro.Valores[1]).Trim();
                        if (string.IsNullOrWhiteSpace(Convert.ToString(registro.Valores[2])))
                            getExistencia = 0;
                        else if (!double.TryParse(Convert.ToString(registro.Valores[2]), out getExistencia))
                            throw new ASSafeMessageException(string.Format("Valor inválido para la existencia: {0}", Convert.ToString(registro.Valores[2])));

                        if (string.IsNullOrWhiteSpace(getProductoCodigo) && string.IsNullOrWhiteSpace(getLocalidad))
                            continue;
                        if (string.IsNullOrWhiteSpace(getProductoCodigo))
                            throw new ASSafeMessageException("No se especificó el número de parte");
                        if (string.IsNullOrWhiteSpace(getLocalidad))
                            throw new ASSafeMessageException("No se especificó la localidad");

                        // Agregar localidad si no existe
                        if (!localidades.ContainsKey(getLocalidad.ToLower()))
                        {
                            localidad = new Localidad();
                            localidad.AlmacenID = toolcrib_id;
                            localidad.Codigo = getLocalidad;
                            localidad.Nombre = getLocalidad;
                            localidad.Save();
                            localidades.Add(getLocalidad.ToLower(), localidad.ID);
                        }
                        // Obtener ID de la localidad
                        localidad_id = localidades[getLocalidad.ToLower()];
                        // Verificar si localidad se encuentra bloqueada por conteo cíclico
                        if (localidadesBloqueadas.ContainsKey(localidad_id))
                            throw new ASSafeMessageException(string.Format("Localidad bloqueada por conteo cíclico: {0}", getLocalidad));

                        // Obtener Producto
                        if (!productos.ContainsKey(getProductoCodigo.ToLower()))
                            throw new ASSafeMessageException(string.Format("Número de parte no encontrado: {0}", getProductoCodigo));
                        else
                            producto = productos[getProductoCodigo.ToLower()];

                        // Preparar entrada
                        if (!setEntradas.ContainsKey(producto.ID))
                            setEntradas.Add(producto.ID, new Tuple<Producto, Dictionary<int, double>>(producto, new Dictionary<int, double>()));

                        if (setEntradas[producto.ID].Item2.ContainsKey(localidad_id))
                            throw new ASSafeMessageException(string.Format("Número de parte y localidad se encuentra repedito en el archivo de importación: Num Parte: {0}, Localidad: {1}",
                                getProductoCodigo, getLocalidad));
                        else
                            setEntradas[producto.ID].Item2.Add(localidad_id, getExistencia);

                        if (!productosIdImportados.ContainsKey(producto.ID))
                            productosIdImportados.Add(producto.ID, producto.ID);
                    }

                }
                catch (ASSafeMessageException e)
                {
                    response.AddErrorMessage(e.Message, row);
                    errorEncontrado = true;
                }
                catch (Exception e)
                {
                    response.AddErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al validar archivo de importación de inventario"), row);
                    errorEncontrado = true;
                }
            }

            if (errorEncontrado)
            {
                response.Success = false;
                return response;
            }
            else if (setEntradas.Count == 0)
                response.SetError("No se encontron registros para importar en el archivo seleccionado. La importación no ha sido realizada");
            else
            {
                // Generar salida de productos que se estan importando
                try
                {
                    salida = null;

                    foreach (Existencia existencia in Existencia.GetExistenciaAlmacen(toolcrib_id).Where(e => productosIdImportados.ContainsKey(e.ProductoID)))
                        if (existencia.Cantidad > 0)
                        {
                            if (salida == null)
                            {
                                salida = new Salida();
                                salida.Save();
                            }

                            salidaDetalle = new SalidaDetalle();
                            salidaDetalle.SalidaID = salida.ID;
                            salidaDetalle.ProductoID = existencia.ProductoID;
                            salidaDetalle.Cantidad = existencia.Cantidad;
                            salidaDetalle.AlmacenID = existencia.AlmacenID;
                            salidaDetalle.LocalidadID = existencia.LocalidadID;
                            salidaDetalle.UnidadMedidaID = existencia.UnidadMedidaID;
                            salidaDetalle.Save();
                        }

                    if (salida != null)
                        salida.Procesar();
                }
                catch (Exception e)
                {
                    response.SetError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar la salida de inventario"));
                    return response;
                }

                // Generar entradas
                try
                {
                    entrada = new Entrada();
                    entrada.Save();

                    foreach (var entradaImp in setEntradas)
                        foreach (var localidadImp in entradaImp.Value.Item2)
                            if (localidadImp.Value > 0)
                            {
                                entradaDetalle = new EntradaDetalle();
                                entradaDetalle.EntradaID = entrada.ID;
                                entradaDetalle.ProductoID = entradaImp.Key;
                                entradaDetalle.Cantidad = localidadImp.Value;
                                entradaDetalle.AlmacenID = toolcrib_id;
                                entradaDetalle.LocalidadID = localidadImp.Key;
                                entradaDetalle.UnidadMedidaID = entradaImp.Value.Item1.UnidadMedidaEntradaID;
                                entradaDetalle.UnidadMedidaFactor = entradaImp.Value.Item1.UnidadMedidaFactor;
                                entradaDetalle.Save();
                            }

                    entrada.Procesar();
                }
                catch (Exception e)
                {
                    response.SetError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar la entrada de inventario"));
                    return response;
                }
            }

            return response;
        }
        private static ImportarResponse ImportarConteoCiclico(List<ImportacionRegistro> registros, ImportarResponse response)
        {
            int row;

            int toolcrib_id, localidadId, productoId;
            string getConteoCiclicoId, getNumParte, getLocalidad;
            double getConteo;
            bool errorEncontrado;

            ConteoCiclico conteoCiclico;
            ConteoCiclicoRegistro conteoCiclicoRegistro;
            Dictionary<string, int> conteoRegistrosIds;
            Dictionary<int, ConteoCiclicoRegistro> conteoRegistros;
            Dictionary<string, int> localidades, productos;

            try
            {
                toolcrib_id = Helper.AlmacenesIDs.Principal;
                if (toolcrib_id == -1)
                    throw new ASSafeMessageException("Almacen \"Toolcrib\" no encontrado.<br /><br />Agrega el almacén para poder importar el inventario");

                // Leer ConteoCiclico
                conteoCiclico = null;
                if (registros.Count >= 9 && registros[1].Valores.Count >= 2)
                {
                    getConteoCiclicoId = Convert.ToString(registros[8].Valores[1]).Trim();
                    if (string.IsNullOrEmpty(getConteoCiclicoId) || !Int32.TryParse(getConteoCiclicoId, out _))
                        throw new ASSafeMessageException("ID de conteo cíclico inválido");
                    conteoCiclico = new ConteoCiclico(Convert.ToInt32(getConteoCiclicoId));
                    if (conteoCiclico == null || conteoCiclico.NotSet)
                        throw new ASSafeMessageException("ID de conteo cíclico inválido");
                    else if (conteoCiclico.Completado)
                        throw new ASSafeMessageException("El conteo cíclico ya fue completado. No puede volver a capturarse");
                }

                conteoRegistrosIds = conteoCiclico.Registros.ToDictionary(ccr => string.Format("{0}|{1}", ccr.LocalidadID, ccr.ProductoID), ccr => ccr.ID);
                conteoRegistros = conteoCiclico.Registros.ToDictionary(ccr => ccr.ID, ccr => ccr);
                productos = Producto.GetList(EmpresaInfo.EmpresaID, false).ToDictionary(p => p.Codigo.ToLower(), p => p.ID);
                localidades = Localidad.GetListByAlmacen(toolcrib_id).ToDictionary(l => l.Codigo.ToLower(), l => l.ID);

                foreach (ConteoCiclicoRegistro reg in conteoRegistros.Select(ccr => ccr.Value))
                    reg.Capturado = false;
            }
            catch (Exception e)
            {
                response.SetError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al importar recibos de material"));
                return response;
            }

            // Validar captura
            localidadId = -1;
            productoId = -1;
            errorEncontrado = false;
            row = 3;
            foreach (ImportacionRegistro registro in registros)
            {
                row++;
                try
                {
                    // Validar template
                    if (registro.Valores.Count < 6)
                        throw new ASSafeMessageException("Renglón inválido, no contiene el número de columnas correcto. Favor de verificar");
                    // Validar encabezado de la plantilla
                    if (row == 13 && (
                        Convert.ToString(registro.Valores[0]) != "Localidad" ||
                        Convert.ToString(registro.Valores[1]) != "Número de Parte" ||
                        Convert.ToString(registro.Valores[2]) != "Descripción" ||
                        Convert.ToString(registro.Valores[3]) != "UM" ||
                        Convert.ToString(registro.Valores[4]) != "Existencia" ||
                        Convert.ToString(registro.Valores[5]) != "Conteo Físico"))
                    {
                        response.SetError("La plantilla utilizada no es la correcta. Favor de utilizar la plantilla proporcionada por el sistema y no modificar los encabezados");
                        return response;
                    }
                    else if (row > 13)
                    {
                        // Leer datos por columna y validar
                        getLocalidad = Convert.ToString(registro.Valores[0]).Trim();
                        if (!string.IsNullOrWhiteSpace(getLocalidad) && localidades.ContainsKey(getLocalidad.ToLower()))
                        {
                            // Validar si existe localidad
                            if (string.IsNullOrWhiteSpace(getLocalidad))
                                throw new ASSafeMessageException("No se especificó la localidad");
                            else if (!localidades.ContainsKey(getLocalidad.ToLower()))
                                throw new ASSafeMessageException(string.Format("Localidad no existe: {0}", getLocalidad));

                            localidadId = localidades[getLocalidad.ToLower()];
                            continue;
                        }
                        else
                        {
                            if (localidadId == -1)
                                throw new ASSafeMessageException("No se ha especificado la localidad");

                            getNumParte = Convert.ToString(registro.Valores[1]).Trim();
                            if (string.IsNullOrWhiteSpace(Convert.ToString(registro.Valores[5])))
                                throw new ASSafeMessageException("No se ha capturado el conteo físico");
                            else if (!double.TryParse(Convert.ToString(registro.Valores[5]), out getConteo))
                                throw new ASSafeMessageException(string.Format("Valor inválido para el coteo físico: {0}", Convert.ToString(registro.Valores[5])));

                            // Validar si existe producto
                            if (string.IsNullOrWhiteSpace(getNumParte))
                                throw new ASSafeMessageException("No se ha especificado el número de parte");
                            else if (!productos.ContainsKey(getNumParte.ToLower()))
                                throw new ASSafeMessageException(string.Format("Número de parte no existe: {0}", getNumParte));

                            productoId = productos[getNumParte.ToLower()];

                            if (!conteoRegistrosIds.ContainsKey(string.Format("{0}|{1}", localidadId, productoId)) ||
                                !conteoRegistros.ContainsKey(conteoRegistrosIds[string.Format("{0}|{1}", localidadId, productoId)]))
                                throw new ASSafeMessageException("Registro inválido. No corresponde a la información contenida en el conteo cíclico");

                            conteoCiclicoRegistro = conteoRegistros[conteoRegistrosIds[string.Format("{0}|{1}", localidadId, productoId)]];
                            conteoCiclicoRegistro.CantidadNueva = getConteo;
                            conteoCiclicoRegistro.Capturado = true;
                        }
                    }

                }
                catch (ASSafeMessageException e)
                {
                    response.AddErrorMessage(e.Message, row);
                    errorEncontrado = true;
                }
                catch (Exception e)
                {
                    response.AddErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al importar captura de conteo cíclico"), row);
                    errorEncontrado = true;
                }
            }

            if (errorEncontrado)
            {
                response.Success = false;
                return response;
            }
            else if (conteoRegistros.Any(ccr => !ccr.Value.Capturado))
                response.SetError("No se han capturado la información para todos los registros del conteo cíclico. Favor de completar la captura e intentar de nuevo.");
            else
            {
                try
                {
                    // Generar recibos de material
                    foreach (ConteoCiclicoRegistro reg in conteoRegistros.Select(ccr => ccr.Value))
                        reg.Save();
                    conteoCiclico.Capturado = true;
                    conteoCiclico.Save();
                }
                catch (Exception e)
                {
                    response.SetError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos capturados"));
                    return response;
                }
            }

            return response;
        }
        #endregion
    }
}