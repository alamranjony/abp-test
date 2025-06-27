using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryCodeDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public string Code { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    public StatusCategory StatusCategory { get; set; }
    public string StatusCategoryName { get; set; } = string.Empty;
    public bool SendProblemBox { get; set; }
    public bool ForceSignByEntry { get; set; }
    public bool LeftAtAddressEntry { get; set; }
    public string? PhoneSystemCode { get; set; }
    public string? PhoneSystemMsgCode { get; set; }
    public string? DepartmentResponse { get; set; }
    public string? WsmCode1 { get; set; }
    public string? WsmCode2 { get; set; }
    public string? EmailFileName { get; set; }
    public string? EmailSubject { get; set; }
    public Guid? TenantId { get; }
}