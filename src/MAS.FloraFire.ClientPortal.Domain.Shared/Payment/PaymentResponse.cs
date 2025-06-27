namespace MAS.FloraFire.ClientPortal.Payment
{
    public static class PaymentResponse
    {
        public const string Success = "00";
        public const string CVV2Mismatch = "N7";
        public const string ExpiredCard = "54";
        public const string CardFormatError = "14";
        public const string DoNotHonor = "05";
        public const string SystemError = "96";
        public const string Error = "06";
        public const string TermIDError = "03";
        public const string ReenterTransaction = "19";
    }
}
