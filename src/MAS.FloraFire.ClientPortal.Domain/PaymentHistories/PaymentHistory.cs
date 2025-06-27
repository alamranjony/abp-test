using System;
using MAS.FloraFire.ClientPortal.Payment;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.PaymentHistories;

public class PaymentHistory : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public string? TransactionId { get; set; }

    public string? ClientTransactionId { get; set; }
    public string? CheckNumber { get; set; }
    public string? GiftCardNumber { get; set; }
    public decimal AuthorizedAmount { get; set; }

    public string? AuthorizationCode { get; set; }

    public decimal AmountCharged { get; set; }

    public decimal PaymentMethodAdditionalFee { get; set; }

    public string? ResponseCode { get; set; }

    public string? ResponseMessage { get; set; }

    public string? Status { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string? CardType { get; set; }

    public string? CardLastFourDigits { get; set; }

    public string? CardBrandTransactionId { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Token { get; set; }

    public Guid OrderId { get; set; }

    public Guid? TenantId { get; set; }

    public Guid CustomerId { get; set; }
    public bool IsSuccess { get; set; }
    public bool IsDeleted { get; set; }
    public string? TransactionNumber { get; set; }
    public bool IsRefunded { get; set; }
}
