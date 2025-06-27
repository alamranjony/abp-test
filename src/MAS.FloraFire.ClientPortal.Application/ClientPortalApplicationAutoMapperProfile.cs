using System;
using AutoMapper;
using MAS.FloraFire.ClientPortal.AccountSettings;
using MAS.FloraFire.ClientPortal.BatchPayments;
using MAS.FloraFire.ClientPortal.CheckInOuts;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.CreditCardSettings;
using MAS.FloraFire.ClientPortal.CustomerComments;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.DeliveryManagement;
using MAS.FloraFire.ClientPortal.Discounts;
using MAS.FloraFire.ClientPortal.Ecom;
using MAS.FloraFire.ClientPortal.EmailDirectories;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.GiftCards;
using MAS.FloraFire.ClientPortal.GlobalSearches;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Media;
using MAS.FloraFire.ClientPortal.Messages;
using MAS.FloraFire.ClientPortal.MessageShortCuts;
using MAS.FloraFire.ClientPortal.MiscOrders;
using MAS.FloraFire.ClientPortal.OpeningBalances;
using MAS.FloraFire.ClientPortal.OrderNotes;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.PaymentTransactionCodes;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.Pictures;
using MAS.FloraFire.ClientPortal.POSPayment;
using MAS.FloraFire.ClientPortal.PrintNode;
using MAS.FloraFire.ClientPortal.ProductRecipes;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.QueuedEmails;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.SalesCommissions;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.ShopDeliveryDetails;
using MAS.FloraFire.ClientPortal.ShopProducts;
using MAS.FloraFire.ClientPortal.Shops;
using MAS.FloraFire.ClientPortal.SmsHistories;
using MAS.FloraFire.ClientPortal.SmsTemplates;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.CardDesignSettings;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.CreditCardSetups;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServiceAllocationSettings;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;
using MAS.FloraFire.ClientPortal.StoreWorkHours;
using MAS.FloraFire.ClientPortal.TermsCodes;
using MAS.FloraFire.ClientPortal.TomTom;
using MAS.FloraFire.ClientPortal.Transactions;
using MAS.FloraFire.ClientPortal.TransactionTypeCategories;
using MAS.FloraFire.ClientPortal.Trips;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.Vehicles;
using MAS.FloraFire.ClientPortal.WireServices;
using MAS.FloraFire.ClientPortal.WireServices.Common;
using MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;
using MAS.FloraFire.ClientPortal.WireServiceShops;
using Volo.Abp.Identity;
using ValueType = MAS.FloraFire.ClientPortal.Values.ValueType;

namespace MAS.FloraFire.ClientPortal;

public class ClientPortalApplicationAutoMapperProfile : Profile
{
    public ClientPortalApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        CreateMap<Country, CountryDto>()
            .ReverseMap();
        CreateMap<Country, CountryLookupDto>().ReverseMap();
        CreateMap<StateProvince, StateProvinceDto>().ReverseMap();
        CreateMap<StateProvince, StateProvinceLookupDto>().ReverseMap();

        CreateMap<CustomerComment, CustomerCommentDto>().ReverseMap();
        CreateMap<CreateUpdateCustomerCommentDto, CustomerComment>().ReverseMap();
        CreateMap<CustomerCommentDto, CreateUpdateCustomerCommentDto>().ReverseMap();

        CreateMap<ValueType, ValueTypeDto>().ReverseMap();
        CreateMap<ValueTypeDto, CreateUpdateValueTypeDto>().ReverseMap();
        CreateMap<CreateUpdateValueTypeDto, ValueType>().ReverseMap();
        CreateMap<ValueType, ValueTypeLookupDto>().ReverseMap();
        CreateMap<Value, ValueDto>().ReverseMap();
        CreateMap<CreateUpdateValueDto, Value>().ReverseMap();

        CreateMap<Customer, CustomerDto>()
            .ForMember(
                dest => dest.CustomerId,
                opt =>
                    opt.MapFrom(src =>
                        src.CustomerId.ToString()
                            .PadLeft(
                                CustomerDefaults.CustomerIdLength,
                                CustomerDefaults.PaddingChar
                            )
                    )
            )
            .ReverseMap()
            .ForMember(
                dest => dest.CustomerId,
                opt => opt.MapFrom(src => int.Parse(src.CustomerId))
            );
        CreateMap<CreateUpdateCustomerDto, CustomerDto>()
            .ForMember(
                dest => dest.CustomerId,
                opt =>
                    opt.MapFrom(src =>
                        src.CustomerId.ToString()
                            .PadLeft(
                                CustomerDefaults.CustomerIdLength,
                                CustomerDefaults.PaddingChar
                            )
                    )
            )
            .ReverseMap()
            .ForMember(
                dest => dest.CustomerId,
                opt => opt.MapFrom(src => int.Parse(src.CustomerId))
            );
        CreateMap<CreateUpdateCustomerDto, Customer>().ReverseMap();

        CreateMap<StoreWorkHour, StoreWorkHourDto>().ReverseMap();
        CreateMap<StoreWorkHourDto, CreateUpdateStoreWorkHourDto>().ReverseMap();
        CreateMap<CreateUpdateStoreWorkHourDto, StoreWorkHour>().ReverseMap();
        CreateMap<StoreWorkHour, StoreWorkHourLookupDto>().ReverseMap();

        CreateMap<EmailDirectory, EmailDirectoryDto>().ReverseMap();
        CreateMap<CreateUpdateEmailDirectoryDto, EmailDirectory>().ReverseMap();
        CreateMap<EmailDirectoryDto, CreateUpdateEmailDirectoryDto>().ReverseMap();

        CreateMap<PhoneDirectory, PhoneDirectoryDto>().ReverseMap();
        CreateMap<CreateUpdatePhoneDirectoryDto, PhoneDirectory>().ReverseMap();
        CreateMap<PhoneDirectoryDto, CreateUpdatePhoneDirectoryDto>().ReverseMap();

        CreateMap<Vehicle, VehicleDto>().ReverseMap();
        CreateMap<CreateUpdateVehicleDto, Vehicle>().ReverseMap();
        CreateMap<VehicleDto, CreateUpdateVehicleDto>().ReverseMap();

        CreateMap<Shop, ShopDto>().ReverseMap();
        CreateMap<Shop, CreateUpdateShopDto>().ReverseMap();
        CreateMap<ShopDeliveryDetail, ShopDeliveryDetailDto>().ReverseMap();
        CreateMap<CreateUpdateShopDeliveryDetailDto, ShopDeliveryDetail>().ReverseMap();
        CreateMap<ShopProduct, ShopProductDto>().ReverseMap();
        CreateMap<CreateUpdateShopProductDto, ShopProduct>().ReverseMap();
        CreateMap<CreateUpdateShopProductDto, Product>().ReverseMap();
        CreateMap<Product, ShopProductDto>().ReverseMap();
        CreateMap<Shop, ShopLookupDto>();

        CreateMap<Store, StoreDto>()
            .ForMember(model => model.StoreWorkHours, options => options.Ignore());
        CreateMap<CreateUpdateStoreDto, Store>();
        CreateMap<StoreDto, CreateUpdateStoreDto>()
            .ForMember(model => model.StoreWorkHours, options => options.Ignore());
        CreateMap<Store, StoreLookupDto>();

        CreateMap<MessageShortCut, MessageShortCutDto>().ReverseMap();
        CreateMap<CreateOrUpdateMessageShortCutDto, MessageShortCut>().ReverseMap();
        CreateMap<MessageShortCutDto, CreateOrUpdateMessageShortCutDto>().ReverseMap();

        CreateMap<AuditType, AuditTypeDto>().ReverseMap();
        CreateMap<AuditType, AuditTypeLookupDto>().ReverseMap();
        CreateMap<AuditTypeDto, CreateUpdateAuditTypeDto>().ReverseMap();
        CreateMap<AuditType, CreateUpdateAuditTypeDto>().ReverseMap();
        CreateMap<AuditLog, AuditLogDto>()
            .ForMember(
                dest => dest.AuditType,
                opt => opt.MapFrom(src => src.AuditType != null ? src.AuditType.Name : null)
            )
            .ForMember(
                dest => dest.StoreName,
                opt => opt.MapFrom(src => src.Store != null ? src.Store.StoreName : null)
            )
            .ReverseMap();
        CreateMap<AuditLogDto, CreateUpdateAuditLogDto>().ReverseMap();
        CreateMap<AuditLog, CreateUpdateAuditLogDto>().ReverseMap();

        CreateMap<ErrorLog, ErrorLogDto>().ReverseMap();
        CreateMap<ErrorLogDto, CreateUpdateErrorLogDto>().ReverseMap();
        CreateMap<ErrorLog, CreateUpdateErrorLogDto>()
            .ForMember(
                dest => dest.Level,
                opt => opt.MapFrom(src => System.Enum.Parse<LogLevel>(src.Level, true))
            )
            .ReverseMap()
            .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level.ToString()));

        CreateMap<GiftCard, GiftCardDto>().ReverseMap();
        CreateMap<GiftCardDto, CreateUpdateGiftCardDto>().ReverseMap();
        CreateMap<CreateUpdateGiftCardDto, GiftCard>()
            .ForMember(dest => dest.StartingAmount, opt => opt.MapFrom(src => src.Balance))
            .ReverseMap();

        CreateMap<GiftCardTransaction, GiftCardTransactionDto>().ReverseMap();
        CreateMap<GiftCardTransactionDto, CreateUpdateGiftCardTransactionDto>().ReverseMap();
        CreateMap<CreateUpdateGiftCardTransactionDto, GiftCardTransaction>().ReverseMap();

        CreateMap<Product, ProductDto>().ReverseMap();
        CreateMap<Product, ProductLookupDto>();
        CreateMap<Product, CreateUpdateProductDto>().ReverseMap();
        CreateMap<Picture, PictureDto>().ReverseMap();
        CreateMap<PictureBinary, PictureBinaryDto>().ReverseMap();
        CreateMap<CreateUpdatePictureDto, Picture>().ReverseMap();

        CreateMap<ShippingService, ShippingServiceDto>();
        CreateMap<ShippingService, CreateUpdateShippingServiceDto>().ReverseMap();

        CreateMap<DeliveryZone, DeliveryZoneDto>().ReverseMap();
        CreateMap<DeliveryZone, CreateUpdateDeliveryZoneDto>().ReverseMap();
        CreateMap<DeliveryZoneDto, CreateUpdateDeliveryZoneDto>().ReverseMap();

        CreateMap<DeliveryCode, DeliveryCodeDto>()
            .ForMember(
                dest => dest.StatusCategoryName,
                opt => opt.MapFrom(src => src.StatusCategory.ToString())
            );
        CreateMap<DeliveryCode, CreateOrUpdateDeliveryCodeDto>().ReverseMap();
        CreateMap<DeliveryCodeDto, CreateOrUpdateDeliveryCodeDto>().ReverseMap();

        CreateMap<DeliverySlot, DeliverySlotDto>().ReverseMap();
        CreateMap<CreateUpdateDeliverySlotDto, DeliverySlot>().ReverseMap();
        CreateMap<DeliverySlotDto, CreateUpdateDeliverySlotDto>().ReverseMap();
        CreateMap<DeliverySlotCutOff, DeliverySlotCutOffDto>().ReverseMap();
        CreateMap<DeliveryMode, DeliveryModeDto>().ReverseMap();
        CreateMap<CreateUpdateDeliveryModeDto, DeliveryMode>().ReverseMap();
        CreateMap<DeliveryModeDto, CreateUpdateDeliveryModeDto>().ReverseMap();
        CreateMap<DeliverySlotModeMap, DeliverySlotModeMapDto>().ReverseMap();

        CreateMap<DeliveryModeDateMap, DeliveryModeDateMapDto>().ReverseMap();
        CreateMap<DeliveryModeDateMap, CreateUpdateDeliveryModeDateDto>().ReverseMap();

        CreateMap<Employee, EmployeeDto>().ReverseMap();
        CreateMap<Employee, CreateUpdateEmployeeDto>().ReverseMap();
        CreateMap<EmployeeDto, CreateUpdateEmployeeDto>().ReverseMap();
        CreateMap<IdentityUser, CreateUpdateEmployeeDto>().ReverseMap();
        CreateMap<IdentityUserCreateDto, CreateUpdateEmployeeDto>().ReverseMap();
        CreateMap<IdentityUserUpdateDto, CreateUpdateEmployeeDto>().ReverseMap();
        CreateMap<Employee, EmployeeLookupDto>();

        CreateMap<SmsTemplate, SmsTemplateDto>().ReverseMap();
        CreateMap<SmsTemplate, CreateUpdateSmsTemplateDto>().ReverseMap();
        CreateMap<SmsTemplateDto, CreateUpdateSmsTemplateDto>().ReverseMap();

        CreateMap<DeliverySlotZoneMap, DeliverySlotZoneMapDto>().ReverseMap();

        CreateMap<DeliveryZoneCoordinate, DeliveryZoneCoordinateDto>().ReverseMap();
        CreateMap<DeliveryZoneCoordinate, CreateUpdateDeliveryZoneCoordinateDto>().ReverseMap();
        CreateMap<DeliveryZoneCoordinateDto, CreateUpdateDeliveryZoneCoordinateDto>().ReverseMap();

        CreateMap<QueuedEmail, CreateUpdateQueuedEmailDto>().ReverseMap();
        CreateMap<QueuedEmail, QueuedEmailDto>().ReverseMap();

        CreateMap<MessageTemplate, CreateOrUpdateMessageTemplateDto>().ReverseMap();
        CreateMap<MessageTemplate, MessageTemplateDto>().ReverseMap();

        CreateMap<CheckInOut, CheckInOutDto>().ReverseMap();
        CreateMap<CheckInOut, CreateUpdateCheckInOutDto>().ReverseMap();

        CreateMap<SmsHistory, SmsHistoryDto>().ReverseMap();
        CreateMap<SmsHistory, CreateUpdateSmsHistoryDto>().ReverseMap();
        CreateMap<SmsHistoryDto, CreateUpdateSmsHistoryDto>().ReverseMap();

        CreateMap<ProductRecipe, ProductRecipeDto>().ReverseMap();
        CreateMap<ProductRecipe, CreateUpdateProductRecipeDto>().ReverseMap();

        CreateMap<Commission, CommissionDto>().ReverseMap();
        CreateMap<Commission, CreateUpdateCommissionDto>().ReverseMap();
        CreateMap<CommissionDto, CreateUpdateCommissionDto>().ReverseMap();

        CreateMap<CommissionOnLocalOrder, CommissionOnLocalOrderDto>().ReverseMap();
        CreateMap<CommissionOnLocalOrder, CreateUpdateCommissionOnLocalOrderDto>().ReverseMap();
        CreateMap<CommissionOnLocalOrderDto, CreateUpdateCommissionOnLocalOrderDto>().ReverseMap();

        CreateMap<CommissionOnWireOrder, CommissionOnWireOrderDto>().ReverseMap();
        CreateMap<CommissionOnWireOrder, CreateUpdateCommissionOnWireOrderDto>().ReverseMap();
        CreateMap<CommissionOnWireOrderDto, CreateUpdateCommissionOnWireOrderDto>().ReverseMap();

        CreateMap<Discount, DiscountDto>().ReverseMap();
        CreateMap<Discount, CreateUpdateDiscountDto>().ReverseMap();
        CreateMap<DiscountDto, CreateUpdateDiscountDto>().ReverseMap();

        CreateMap<WireServiceShop, WireServiceShopDto>().ReverseMap();
        CreateMap<WireServiceShop, CreateUpdateWireServiceShopDto>().ReverseMap();

        CreateMap<DeliveryShortCode, DeliveryShortCodeDto>().ReverseMap();
        CreateMap<DeliveryShortCodeDto, CreateUpdateDeliveryShortCodeDto>().ReverseMap();
        CreateMap<DeliveryShortCode, CreateUpdateDeliveryShortCodeDto>().ReverseMap();

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.SubOrderDtos, opt => opt.MapFrom(src => src.SubOrders))
            .ReverseMap();

        CreateMap<OrderDto, CreateUpdateOrderDto>().ReverseMap();
        CreateMap<CreateUpdateOrderDto, Order>()
            .ForMember(dest => dest.DeliveryTotal, opt => opt.MapFrom(src => src.DeliveryFeeTotal));
        CreateMap<SubOrder, SubOrderDto>()
            .ForMember(dest => dest.DeliveryDetail, opt => opt.MapFrom(src => src.DeliveryDetail))
            .ReverseMap();
        CreateMap<SubOrderDto, CreateUpdateSubOrderDto>().ReverseMap();
        CreateMap<CreateUpdateSubOrderDto, SubOrder>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ReverseMap()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<Order, CreateUpdateOrderDto>()
            .ForMember(
                dest => dest.CreateUpdateSubOrderDtos,
                opt => opt.MapFrom(src => src.SubOrders)
            );

        CreateMap<PaymentHistory, PaymentHistoryDto>().ReverseMap();
        CreateMap<PaymentHistory, PaymentHistoryLookUpDto>().ReverseMap();
        CreateMap<PaymentHistory, CreatePaymentHistoryDto>().ReverseMap();
        CreateMap<ApplyPaymentDto, CreatePaymentHistoryDto>()
            .ForMember(dest => dest.AmountCharged, opt => opt.MapFrom(src => src.PaidAmount));

        CreateMap<RefundPaymentDto, CreatePaymentHistoryDto>()
            .ForMember(dest => dest.AmountCharged, opt => opt.MapFrom(src => src.PaidAmount));

        CreateMap<CustomerCardHistory, CustomerCardHistoryDto>().ReverseMap();
        CreateMap<CustomerCardHistory, CreateCustomerCardHistoryDto>().ReverseMap();

        CreateMap<Recipient, RecipientDto>().ReverseMap();
        CreateMap<Recipient, CreateUpdateRecipientDto>().ReverseMap();
        CreateMap<RecipientDto, CreateUpdateRecipientDto>().ReverseMap();

        CreateMap<DeliveryDetail, RecipientDeliveryDetailDto>().ReverseMap();
        CreateMap<DeliveryDetail, CreateUpdateRecipientDeliveryDetailDto>().ReverseMap();
        CreateMap<RecipientDeliveryDetailDto, CreateUpdateRecipientDeliveryDetailDto>()
            .ReverseMap();

        CreateMap<RecipientPersonalization, RecipientPersonalizationDto>().ReverseMap();
        CreateMap<CreateUpdateRecipientPersonalizationDto, RecipientPersonalization>();
        CreateMap<RecipientPersonalizationDto, CreateUpdateRecipientPersonalizationDto>()
            .ReverseMap();

        CreateMap<CustomerHouseAccount, CustomerHouseAccountDto>().ReverseMap();
        CreateMap<CustomerHouseAccount, CreateUpdateCustomerHouseAccountDto>().ReverseMap();
        CreateMap<CustomerHouseAccountDto, CreateUpdateCustomerHouseAccountDto>().ReverseMap();
        CreateMap<UpdateHouseAccountConfigDto, CustomerHouseAccount>().ReverseMap();

        CreateMap<CustomerHouseAccount, HouseAccountBillingHistory>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<RecipientPersonalizationDto, CreateUpdateRecipientPersonalizationDto>()
            .ReverseMap();

        CreateMap<CreateUpdateOpeningBalanceDto, OpeningBalance>().ReverseMap();
        CreateMap<OpeningBalance, OpeningBalanceDto>().ReverseMap();

        CreateMap<FinancialTransaction, FinancialTransactionDto>()
            .ForMember(
                dest => dest.ReferenceNumber,
                opt =>
                    opt.MapFrom(src =>
                        $"{FinancialTransactionDefaults.Prefix}{src.ReferenceNumber.ToString().PadLeft(FinancialTransactionDefaults.ReferenceNumberLength - FinancialTransactionDefaults.Prefix.Length, '0')}"
                    )
            )
            .ForMember(
                dest => dest.OrderNumber,
                opt => opt.MapFrom(src => src.Order != null ? src.Order.OrderNumber : (int?)null)
            )
            .ForMember(
                dest => dest.NetAmount,
                opt => opt.MapFrom(src => src.TotalAmount - src.PaidAmount)
            )
            .ReverseMap()
            .ForMember(
                dest => dest.ReferenceNumber,
                opt =>
                    opt.MapFrom(src =>
                        int.Parse(
                            src.ReferenceNumber.Substring(
                                FinancialTransactionDefaults.Prefix.Length
                            )
                        )
                    )
            );
        CreateMap<FinancialTransaction, CreateUpdateFinancialTransactionDto>().ReverseMap();
        CreateMap<FinancialTransactionDto, CreateUpdateFinancialTransactionDto>().ReverseMap();

        CreateMap<CreateUpdateOrderNoteDto, OrderNote>().ReverseMap();
        CreateMap<OrderNote, OrderNoteDto>().ReverseMap();

        CreateMap<AccountSettingDto, AccountSettingResponseDto>().ReverseMap();

        CreateMap<PaymentTransactionCode, CreateUpdatePaymentTransactionCodeDto>().ReverseMap();
        CreateMap<PaymentTransactionCodeDto, CreateUpdatePaymentTransactionCodeDto>().ReverseMap();
        CreateMap<PaymentTransactionCode, PaymentTransactionCodeDto>().ReverseMap();

        CreateMap<CreditCardSetup, CreditCardSetupDto>().ReverseMap();
        CreateMap<CreateUpdateCreditCardSetupDto, CreditCardSetup>().ReverseMap();
        CreateMap<CreditCardSetupDto, CreditCardSettingDto>().ReverseMap();

        CreateMap<WireServiceAllocationSetting, WireServiceAllocationSettingDto>().ReverseMap();
        CreateMap<CreateUpdateWireServiceAllocationSettingDto, WireServiceAllocationSetting>()
            .ReverseMap();
        CreateMap<CreditCardSetupDto, CreditCardSettingDto>().ReverseMap();

        CreateMap<WireServiceSetup, WireServiceSetupDto>().ReverseMap();
        CreateMap<WireServiceSetup, CreateUpdateWireServiceSetupDto>().ReverseMap();

        CreateMap<PaymentMaster, PaymentMasterWithDetailsDto>().ReverseMap();
        CreateMap<PaymentDetail, PaymentDetailsDto>().ReverseMap();
        CreateMap<CreateUpdatePaymentMasterDto, PaymentMaster>().ReverseMap();
        CreateMap<CreateUpdatePaymentDetailsDto, PaymentDetail>().ReverseMap();

        CreateMap<CreateUpdateMiscOrderDto, MiscOrder>().ReverseMap();
        CreateMap<MiscOrder, MiscOrderDto>().ReverseMap();

        CreateMap<CorporateSettingDto, CreateUpdateCorporateSettingDto>().ReverseMap();

        CreateMap<BatchDetail, CreateUpdateBatchDetailDto>().ReverseMap();
        CreateMap<BatchDetailDto, CreateUpdateBatchDetailDto>().ReverseMap();
        CreateMap<BatchDetail, BatchDetailDto>().ReverseMap();

        CreateMap<BatchInvoice, CreateUpdateBatchInvoiceDto>().ReverseMap();
        CreateMap<BatchInvoiceDto, CreateUpdateBatchDetailDto>().ReverseMap();
        CreateMap<BatchInvoice, BatchInvoiceDto>().ReverseMap();

        CreateMap<CreateUpdateBatchAccountDto, BatchAccount>()
            .ForMember(
                dest => dest.CustomerNo,
                opt => opt.MapFrom(src => int.Parse(src.CustomerNo))
            )
            .ReverseMap();
        CreateMap<BatchAccountDto, CreateUpdateBatchAccountDto>().ReverseMap();
        CreateMap<BatchAccount, BatchAccountDto>()
            .ForMember(
                dest => dest.CustomerNo,
                opt =>
                    opt.MapFrom(src =>
                        src.CustomerNo.ToString()
                            .PadLeft(
                                CustomerDefaults.CustomerIdLength,
                                CustomerDefaults.PaddingChar
                            )
                    )
            );

        CreateMap<DeliverySlotSubOrderMap, DeliverySlotSubOrderMapDto>().ReverseMap();
        CreateMap<DeliverySlotSubOrderMap, CreateUpdateDeliverySlotSubOrderMapDto>().ReverseMap();

        CreateMap<Trip, TripDto>();

        CreateMap<CreateUpdateTripDto, Trip>()
            .ForMember(
                dest => dest.TripDate,
                opt => opt.MapFrom(src => DateOnly.FromDateTime(src.TripDate))
            );

        CreateMap<TripSubOrderMap, TripSubOrderMapDto>().ReverseMap();
        CreateMap<TripSubOrderMap, DeliverySlotSubOrderMapDto>().ReverseMap();
        CreateMap<TripSubOrderMap, CreateUpdateTripSubOrderMapDto>().ReverseMap();

        CreateMap<WireServiceSender, WireServiceSenderDto>().ReverseMap();

        CreateMap<TomTomApiKeySettings, TomTomApiKeySettingsDto>().ReverseMap();
        CreateMap<TomTomApiKeySettings, CreateUpdateTomTomApiKeySettingsDto>().ReverseMap();

        CreateMap<DeliveryDetail, DeliveryDetailsDto>().ReverseMap();

        CreateMap<WireServiceMessage, WireServiceMessageDto>().ReverseMap();
        CreateMap<WireServiceMessage, CreateUpdateWireServiceMessageDto>().ReverseMap();
        CreateMap<CreateUpdateWireServiceMessageDto, WireServiceMessageDto>().ReverseMap();

        CreateMap<ImportDeliveryZoneDto, DeliveryZone>();

        CreateMap<Message, MessageDto>().ReverseMap();
        CreateMap<MessageDelivery, MessageDeliveryDto>().ReverseMap();
        
        CreateMap<Customer, CustomerExportDto>();

        CreateMap<TermsCode, TermsCodeDto>().ReverseMap();
        CreateMap<CreateUpdateTermsCodeDto, TermsCode>().ReverseMap();

        CreateMap<WireServiceOrderAdditionalData, WireServiceOrderAdditionalDataDto>()
            .ForMember(dest => dest.ReceiverShopDto, opt => opt.MapFrom(src => src.ReceiverShop))
            .ForMember(dest => dest.StoreDto, opt => opt.MapFrom(src => src.Store))
            .ReverseMap()
            .ForMember(dest => dest.ReceiverShop, opt => opt.Ignore())
            .ForMember(dest => dest.Store, opt => opt.Ignore());
        CreateMap<WireServiceOrderAdditionalData, CreateUpdateWireServiceOrderAdditionalDataDto>()
            .ReverseMap();
        CreateMap<
            WireServiceOrderAdditionalDataDto,
            CreateUpdateWireServiceOrderAdditionalDataDto
        >()
            .ReverseMap();

        CreateMap<Computer, ComputerDto>().ReverseMap();
        CreateMap<Printer, PrinterDto>().ReverseMap();
        CreateMap<PrinterSetup, PrinterSetupDto>().ReverseMap();
        CreateMap<Capabilities, CapabilitiesDto>().ReverseMap();

        CreateMap<OrderSummary, GlobalOrderSearchResultListItemDto>();

        CreateMap<CardDesignSetting, CardDesignSettingDto>().ReverseMap();
        CreateMap<CreateUpdateCardDesignSettingDto, CardDesignSetting>().ReverseMap();
    }
}
