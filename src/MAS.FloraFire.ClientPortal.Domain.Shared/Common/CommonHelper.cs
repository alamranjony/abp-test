using System.Linq;
using MAS.FloraFire.ClientPortal.Orders;

namespace MAS.FloraFire.ClientPortal.Common
{
    public partial class CommonHelper
    {
        #region Ctor

        static CommonHelper() { }

        #endregion

        #region Methods

        public static string EnsureNumericOnly(string str)
        {
            return string.IsNullOrEmpty(str)
                ? string.Empty
                : new string(str.Where(char.IsDigit).ToArray());
        }

        public static string EnsureNotNull(string str)
        {
            return str ?? string.Empty;
        }

        public static bool AreNullOrEmpty(params string[] stringsToValidate)
        {
            return stringsToValidate.Any(string.IsNullOrEmpty);
        }

        public static string GetFullAddress(
            string address1,
            string? address2,
            string city,
            string state,
            string country,
            string zip
        )
        {
            return string.Join(
                " ",
                new[] { address1, address2, city, state, country, zip }.Where(s =>
                    !string.IsNullOrWhiteSpace(s)
                )
            );
        }

        public static bool IsDesignModuleNotApplicable(OrderType ordreType)
        {
            return ordreType == OrderType.IV
                || ordreType == OrderType.IVCR
                || ordreType == OrderType.SWCR
                || ordreType == OrderType.PU;
        }

        #endregion
    }
}
