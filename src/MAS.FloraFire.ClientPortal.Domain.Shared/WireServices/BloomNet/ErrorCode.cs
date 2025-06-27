using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public enum ErrorCode
{
    [XmlEnum("1")]
    InternalSystemIssue = 1,

    [XmlEnum("2")]
    FunctionNotSupported = 2,

    [XmlEnum("3")]
    MissingDataInRequest = 3,

    [XmlEnum("5")]
    GetRequestNotSupported = 5,

    [XmlEnum("6")]
    MalformedXml = 6,

    [XmlEnum("7")]
    InvalidXml = 7,

    [XmlEnum("8")]
    UserNotAuthenticated = 8,

    [XmlEnum("9")]
    MissingMessagesInXml = 9,

    [XmlEnum("10")]
    MissingRequiredElement = 10,

    [XmlEnum("12")]
    WrongFormatElements = 12,

    [XmlEnum("13")]
    NonPermittedValues = 13,

    [XmlEnum("14")]
    MissingValuesInRequiredElements = 14,

    [XmlEnum("15")]
    MessageNotAcceptedOrderNotAccepted = 15,

    [XmlEnum("16")]
    MessageNotAcceptedOrderNotFound = 16,

    [XmlEnum("17")]
    SendingShopDoesNotExist = 17,

    [XmlEnum("18")]
    ReceivingShopDoesNotExist = 18,

    [XmlEnum("19")]
    FulfillingShopDoesNotExist = 19,

    [XmlEnum("20")]
    SendingShopNotDirectPay = 20,

    [XmlEnum("21")]
    FulfillingShopNotDirectPay = 21,

    [XmlEnum("22")]
    UnacceptableCutoffTime = 22,

    [XmlEnum("23")]
    ShopNotAvailableForDelivery1 = 23,

    [XmlEnum("24")]
    ShopNotAvailableForDelivery2 = 24,

    [XmlEnum("25")]
    NoDataFound = 25,

    [XmlEnum("26")]
    SystemTypeNotSupported = 26,

    [XmlEnum("27")]
    ShopCodeMismatchInSecurityFragment = 27,

    [XmlEnum("28")]
    MessageSentForOtherShopsOrder = 28,

    [XmlEnum("29")]
    SenderSameAsReceiver = 29,

    [XmlEnum("30")]
    ReceiverNotSameAsFulfiller = 30,

    [XmlEnum("31")]
    NeitherSenderNorReceiverIsFulfiller = 31,

    [XmlEnum("32")]
    SenderSameAsFulfiller = 32,

    [XmlEnum("33")]
    ReceiverNotExpectedShop = 33, // 00800000
 
    [XmlEnum("34")]
    FulfillerNotExpectedShop = 34, // 00800000

    [XmlEnum("35")]
    OutboundRequestFulfillerMismatch = 35,

    [XmlEnum("36")]
    InvalidDataFound = 36,

    [XmlEnum("37")]
    DuplicateAuthenticationError = 37,

    [XmlEnum("38")]
    OrderSenderMismatchWithMessageSender = 38,

    [XmlEnum("39")]
    OrderReceiverMismatchWithMessageReceiver = 39,

    [XmlEnum("40")]
    OrderFulfillerMismatchWithMessageFulfiller = 40,

    [XmlEnum("41")]
    FailedToGenerateInternalIds = 41,

    [XmlEnum("42")]
    RejectMessageNotAllowedByOrderShop = 42, // Use cancel instead

    [XmlEnum("43")]
    CancelMessageNotAllowedByFulfillingShop = 43, // Use reject instead

    [XmlEnum("44")]
    NoValidSearchOptionsProvided = 44,

    [XmlEnum("45")]
    NoSearchOptionProvided = 45,

    [XmlEnum("46")]
    MultipleSearchOptionsProvided = 46,

    [XmlEnum("47")]
    OrderAlreadyInSystem = 47,

    [XmlEnum("48")]
    MalformedConfigurationXml = 48,

    [XmlEnum("49")]
    InvalidConfigurationXml = 49,

    [XmlEnum("51")]
    AtLeastOneElementRequired = 51,

    [XmlEnum("52")]
    ShopCodeDoesNotExist = 52,

    [XmlEnum("53")]
    ShopNotActive = 53,

    [XmlEnum("54")]
    ShopDoesNotAcceptOrders = 54,

    [XmlEnum("55")]
    NoShopsFoundMatchingCriteria = 55,

    [XmlEnum("56")]
    AllShopInfoUnavailable = 56,

    [XmlEnum("57")]
    NoValidAuditSearchOptions = 57,

    [XmlEnum("58")]
    NoAuditSearchOptionProvided = 58,

    [XmlEnum("59")]
    MultipleAuditSearchOptionsProvided = 59,

    [XmlEnum("60")]
    FieldDataTooLong = 60,

    [XmlEnum("62")]
    NoMessagesFoundMatchingCriteria = 62,

    [XmlEnum("63")]
    ShopMayNotUseCommunication = 63,

    [XmlEnum("64")]
    DenialTimeout = 64,

    [XmlEnum("65")]
    OrderAlreadyRejectedOrCancelled = 65,

    [XmlEnum("66")]
    DenialWithoutCancelMessage = 66,

    [XmlEnum("67")]
    MessageSenderNotOrderRelated = 67,

    [XmlEnum("68")]
    MessageReceiverNotOrderRelated = 68,

    [XmlEnum("69")]
    ReceiverMustBeOrderSender = 69,
}
