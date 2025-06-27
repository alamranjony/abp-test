using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Ecom;

public class SubscriptionPackageDto : EntityDto<int>
{
    public required string Name { get; set; }
    public decimal MonthlyPrice { get; set; }
    public decimal YearlyPrice { get; set; }
    public decimal DiscountFee { get; set; }
    public bool IsDiscountFeeEnabled { get; set; }
    public decimal SeasonalLicenseFee { get; set; }
    public bool IsActive { get; set; }
}
