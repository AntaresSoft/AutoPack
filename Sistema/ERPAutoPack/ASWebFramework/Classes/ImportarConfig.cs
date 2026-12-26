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
        public enum TiposImportacion { None }
        #endregion

        // Configuración para cada tipo de importación
        private static ImportacionInfo GetImportacionInfo(TiposImportacion tipo)
        {
            ImportacionInfo impInfo;

            switch (tipo)
            {
                default:
                    impInfo = new ImportacionInfo();
                    break;
            }

            return impInfo;
        }

        #region FuncionesImportacion
        #endregion
    }
}