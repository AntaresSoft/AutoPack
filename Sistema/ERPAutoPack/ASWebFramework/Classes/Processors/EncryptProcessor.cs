using AntaresSoft;

namespace ASWebFramework.Processors
{
    public class EncryptProcessor
    {
        public static string Encrypt(string data) => ASEncryption.Encrypt(data,
            AntaresSoft.ASApplications.AppSettings.EncryptKey,
            AntaresSoft.ASApplications.AppSettings.EncryptIV,
            System.Security.Cryptography.PaddingMode.PKCS7);

        public static string Decrypt(string data) => ASEncryption.Decrypt(data,
            AntaresSoft.ASApplications.AppSettings.EncryptKey,
            AntaresSoft.ASApplications.AppSettings.EncryptIV,
            System.Security.Cryptography.PaddingMode.PKCS7);
    }
}