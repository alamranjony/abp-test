namespace MAS.FloraFire.ClientPortal.OpeningBalances;

public class OpeningBalancePaidAmountsDto
{
    public decimal OpeningBalance { get; set; }
    public decimal TotalCashAmount { get; set; }
    public decimal TotalCheckAmount { get; set; }
    public decimal TotalCardAmount { get; set; }
    public decimal TotalHouseAccountAmount { get; set; }
    public decimal TotalGiftCardAmount { get; set; }
}
