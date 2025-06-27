using System;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Shops;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.WireServices.Common;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.WireServices;

public class WireServiceOrderAdditionalData : AuditedEntity<Guid>, IMultiTenant
{
    public WireService WireService { get; set; }
    public Guid StoreId { get; set; }
    public Guid OrderId { get; set; }
    public Guid SubOrderId { get; set; }
    public Guid? ReceiverShopId { get; set; }
    public DateTime? SendTime { get; set; }
    public DateTime? ResponseTime { get; set; }
    public DateTime? RejectTime { get; set; }
    public WireServiceOrderStatus WireServiceOrderStatus { get; set; }
    public string? RejectMessage { get; set; }
    public string? BloomNetBmtOrderNumber { get; set; }
    public string? BloomNetBmtSeqNumberOfOrder { get; set; }
    public string? BloomNetBmtSeqNumberOfMessage { get; set; }
    public string? BloomNetInWireSequenceNo { get; set; }
    public string? FtdExternalReferenceNumber { get; set; }
    public string? FtdReferenceNumber { get; set; }
    public long FtdTransmissionId { get; set; }
    public int FtdOrderSequenceNumber { get; set; }
    public int FtdAdminSequenceNumber { get; set; }
    public string? TelefloraTransactionId { get; set; }
    public string? TelefloraOperator { get; set; }
    public string? TelefloraReceiverSequenceNumber { get; set; }
    public string? TelefloraSenderSequenceNumber { get; set; }
    public string? MasOrderNumber { get; set; }
    public string? MasMessageId { get; set; }
    public string? FsnOrderId { get; set; }

    public Store? Store { get; set; }
    public Shop? ReceiverShop { get; set; }
    public Guid? TenantId { get; set; }
}
