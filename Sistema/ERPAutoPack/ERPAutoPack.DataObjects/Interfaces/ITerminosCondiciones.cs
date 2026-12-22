using ERPAutoPack.DataObjects.ASEntities;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.Interfaces
{
    public interface ITerminosCondiciones
    {
        string TermCondAreaCode { get; }
        bool NoAgregarTerminosCondiciones { get; set; }
        List<TerminoCondicion> TerminosCondiciones { get; }

        void IniciarTerminosCondiciones();
        TerminoCondicion AgregarTerminoCondicion(string descripcion);
        void GetTerminosCondiciones();
    }
}
