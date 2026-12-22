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

        public static bool CuentasPorPagarVencimientoPago(int empresaId, out int count)
        {
            int diasNotVencimiento;
            diasNotVencimiento = SysSetting.GetSettingValueByKey(LocalConstants.SettingsKeys.Notificaciones.DiasVencimientoPago, 0);

            count = CuentaPorPagar.GetList(empresaId).Count(cpp => 
                !cpp.Cancelado && !cpp.Pagado &&
                (cpp.FechaProgramadaPago < DateTime.Now || cpp.FechaProgramadaPago < DateTime.Today.AddDays(diasNotVencimiento + 1)));

            return count > 0;
        }

        public static bool InventarioBajoMinimo(int empresaId, out int count)
        {
            count = Views.InventarioVistas.GetProductosBajoMinimo(empresaId).Where(pbm => pbm.Reordenar).Count();

            return count > 0;
        }
    }
}