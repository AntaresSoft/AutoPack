using System;

namespace AntaresSoft.Interfaces
{
    public interface IExistencia : IASEObject
    {
        int ProductoID { get; set; }
        int AlmacenID { get; set; }
        int LocalidadID { get; set; }
        DateTime FechaCreado { get; set; }
        double Cantidad { get; set; }
        int UnidadMedidaID { get; set; }

        void AddMovimiento(ASInventarios.TipoMovimientoExistencia tipo, string origen, string origenReferencia, double cantidad, string username);
    }
}
