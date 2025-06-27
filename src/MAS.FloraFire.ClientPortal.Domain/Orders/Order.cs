using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Stores;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Orders;

public class Order : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int OrderNumber { get; set; }
    public decimal OrderTotal { get; set; }
    public decimal DeliveryTotal { get; set; }
    public decimal OrderDiscount { get; set; }
    public Guid? DiscountCodeId { get; set; }
    public bool IsPartialPaymentAllowed { get; set; }
    public Guid? ShopId { get; set; }
    public Guid? CustomerId { get; set; }
    public bool IsActive { get; set; }
    public Guid? CancelSaleReasonValueId { get; set; }
    public decimal TipAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal TaxAmount { get; set; }

    public Guid? TipValueTypeId { get; set; }

    public OrderType OrderType { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public OrderDeliveryStatus DeliveryStatus { get; set; }
    public ReviewType? ReviewType { get; set; }
    public ReviewStatus? ReviewStatus { get; set; }

    public List<SubOrder> SubOrders { get; set; } = [];
    public Guid? TenantId { get; set; }
    public required string EmployeeId { get; set; }
    public Guid? CurrentStoreId { get; set; }
    public bool IsGiftCardOrder { get; set; }
    public Guid? ParentOrderId { get; set; }
    public WireService WireServiceType { get; set; }
    public string? WireServiceOrderId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public DateTime AssignedDateTime { get; set; }
    public IdentityUser? AssignedUser { get; set; }
    public Store? CurrentStore { get; set; }
    public string? AdditionalComment { get; set; }
    public DateTime? CanceledDateTime { get; set; }
    public Guid? ReplacementReasonValueId { get; set; }
    public decimal ChangeDueAmount { get; set; }
}
