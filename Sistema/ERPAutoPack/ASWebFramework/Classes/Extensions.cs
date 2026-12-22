using ERPAutoPack.DataObjects.ASEntities;

namespace ASWebFramework
{
    public static class Extensions
    {
        public static bool EsEmpresaMexicana(this Empresa empresa) => empresa.Direccion.ClavePais == LocalConstants.PaisesClaves.Mexico;
    }
}