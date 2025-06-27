namespace MAS.FloraFire.ClientPortal.PrintNode;

public static class PrintNodeDefaults
{
    public const string AuthHeaderScheme = "Basic";
    public const string DefaultApiDescription = "MAS_API";
    public const string PrimaryUserUsername = "admin";
    public const string ChildAccountByEmailHeaderKey = "X-Child-Account-By-Email";
    public const string ChildAccountByIdHeaderKey = "X-Child-Account-By-Id";
    public const string PdfBase64ContentType = "pdf_base64";
    public const int PrintJobExpirationInSecond = 86400;
    public const int MaxRetryAttempts = 3;
    public const int RetryDelayMilliseconds = 1000;

    private const string BaseUrl = "https://api.printnode.com";
    public const string WhoAmIUrl = BaseUrl + "/whoami";
    public const string ComputersUrl = BaseUrl + "/computers";
    public const string PrintersUrl = BaseUrl + "/printers";
    public const string AccountUrl = BaseUrl + "/account";
    public const string PrintJobUrl = BaseUrl + "/printjobs";
    public const string DefaultApiKeyUrl = BaseUrl + "/account/apikey/" + DefaultApiDescription;
}
