using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;

namespace ASWebFramework
{
    public static class Notificaciones
    {
        public static bool FacturasVencimientoPago(int empresaId, out int count)
        {
            int diasNotVencimiento;
            diasNotVencimiento = SysSetting.GetSettingValueByKey(LocalConstants.SettingsKeys.Notificaciones.DiasVencimientoPago, 0);

            count = Views.FacturacionVistas.GetFacturasVista(empresaId, Factura.GetFacturasEmitidasPendientePago(empresaId).ToList())
                .Count(f => f.PagoVencido || f.PagoPorVencer);

            return count > 0;
        }
    }
}