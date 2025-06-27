namespace MAS.FloraFire.ClientPortal.Defaults;

public static class CertificateDefaults
{
    public static string CertificateSigningFileName => "cert-signing.pfx";
    public static string CertificatePassPhrase => "AppCertificate:X590";
    public static string CertificateValidDuration => "AppCertificate:ValidDuration";
    public static string CertificateSigning => "CN=Fabrikam Signing Certificate";
    public static string CertificateEncryptionFileName => "cert-encryption.pfx";
    public static string CertificateEncryption => "CN=Fabrikam Encryption Certificate";
}
