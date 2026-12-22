using System.Collections.Generic;

namespace AntaresSoft.Interfaces
{
    public interface IProducto
    {
        bool Estructurado { get; set; }

        List<IExistencia> GetExistencias(IAlmacen almacen, ILocalidad localidad);

        IExistencia AddExistencia(IAlmacen almacen, int unidadMedidaId);
        IExistencia AddExistencia(ILocalidad localidad, int unidadMedidaId);
    }
}
