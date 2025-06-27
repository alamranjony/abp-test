using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public enum DetailedErrorCode
{
    // Internal System Errors
    [XmlEnum("1000")]
    InternalSystemIssue = 1000,

    [XmlEnum("1001")]
    FailedToGenerateUniqueIds = 1001,

    [XmlEnum("1002")]
    InvalidConfigurationFileXml = 1002,

    [XmlEnum("1003")]
    NotWellFormedConfigurationFileXml = 1003,

    // Issue with Request Parameters
    [XmlEnum("2000")]
    UnsupportedFunction = 2000,

    [XmlEnum("2001")]
    MissingXmlData = 2001,

    [XmlEnum("2002")]
    UnsupportedGetRequest = 2002,

    // Issue with Passed XML
    [XmlEnum("3000")]
    XmlNotWellFormed = 3000,

    [XmlEnum("3001")]
    XmlNotValid = 3001,

    [XmlEnum("3002")]
    MissingMessagesInXml = 3002,

    [XmlEnum("3003")]
    MissingValidMemberSearchOptions = 3003,

    [XmlEnum("3004")]
    MissingMemberSearchOptions = 3004,

    [XmlEnum("3005")]
    MultipleMemberSearchOptions = 3005,

    [XmlEnum("3006")]
    MissingValidAuditSearchOptions = 3006,

    [XmlEnum("3007")]
    MissingAuditSearchOptions = 3007,

    [XmlEnum("3008")]
    MultipleAuditSearchOptions = 3008,

    // Data Issues
    [XmlEnum("4000")]
    RequiredElementMissing = 4000,

    [XmlEnum("4001")]
    SecurityElementMissing = 4001,

    [XmlEnum("4002")]
    MemberDirectorySearchOptionsMissing = 4002,

    [XmlEnum("4003")]
    AuditSearchOptionsMissing = 4003,

    [XmlEnum("4300")]
    InvalidFormatInXmlElements = 4300,

    [XmlEnum("4301")]
    InvalidAvailabilityDate = 4301,

    [XmlEnum("4302")]
    InvalidDeliveryDate = 4302,

    [XmlEnum("4303")]
    InvalidMessageCreateTimestamp = 4303,

    [XmlEnum("4304")]
    InvalidOrderDeliveredDate = 4304,

    [XmlEnum("4305")]
    InvalidLoadedDate = 4305,

    [XmlEnum("4306")]
    InvalidOrderCaptureDate = 4306,

    [XmlEnum("4307")]
    InvalidShippingDate = 4307,

    [XmlEnum("4308")]
    InvalidStartDate = 4308,

    [XmlEnum("4309")]
    InvalidEndDate = 4309,

    [XmlEnum("4310")]
    InvalidAuditDate = 4310,

    [XmlEnum("4311")]
    NonNumericBloomlinkOrderNumber = 4311,

    [XmlEnum("4312")]
    NonNumericBloomlinkSequenceOrder = 4312,

    [XmlEnum("4313")]
    NonNumericBloomlinkSequenceMessage = 4313,

    // Non-permitted Values
    [XmlEnum("4600")]
    NonPermittedValuesInXml = 4600,

    [XmlEnum("4601")]
    InvalidOccasionCode = 4601,

    [XmlEnum("4602")]
    InvalidWireServiceCode = 4602,

    [XmlEnum("4603")]
    InvalidRecipientState = 4603,

    [XmlEnum("4604")]
    InvalidRecipientStateInternationalOrder = 4604,

    [XmlEnum("4605")]
    InvalidMessageDirection = 4605,

    [XmlEnum("4606")]
    InvalidRecipientStateOrder = 4606,

    // Missing Values in XML
    [XmlEnum("5000")]
    MissingRequiredValues = 5000,

    [XmlEnum("5001")]
    MissingBmtOrderNumber = 5001,

    [XmlEnum("5002")]
    MissingBmtSequenceNumber = 5002,

    [XmlEnum("5003")]
    MissingMessageType = 5003,

    [XmlEnum("5004")]
    MissingSendingShopCode = 5004,

    [XmlEnum("5005")]
    MissingReceivingShopCode = 5005,

    [XmlEnum("5006")]
    MissingFulfillingShopCode = 5006,

    [XmlEnum("5007")]
    MissingIdentifiersSection = 5007,

    [XmlEnum("5008")]
    MissingCustomPosIdentifiers = 5008,

    [XmlEnum("5009")]
    MissingGeneralIdentifiers = 5009,

    [XmlEnum("5010")]
    MissingMessageSequenceNumber = 5010,

    [XmlEnum("5011")]
    MissingExternalShopOrderNumber = 5011,

    [XmlEnum("5012")]
    MissingExternalShopMessageNumber = 5012,

    [XmlEnum("5013")]
    MissingMessageCreateTimestamp = 5013,

    [XmlEnum("5014")]
    MissingUsernameInSecuritySection = 5014,

    [XmlEnum("5015")]
    MissingPasswordInSecuritySection = 5015,

    [XmlEnum("5016")]
    MissingShopCodeInSecuritySection = 5016,

    [XmlEnum("5017")]
    MissingDeliveryDate = 5017,

    [XmlEnum("5018")]
    MissingShopCode = 5018,

    [XmlEnum("5019")]
    MissingAvailabilityDate = 5019,

    [XmlEnum("5020")]
    MissingDateOrderDelivered = 5020,

    [XmlEnum("5021")]
    MissingSignature = 5021,

    [XmlEnum("5022")]
    MissingLoadedDate = 5022,

    [XmlEnum("5023")]
    MissingExternalShopOrderNumberAgain = 5023,

    [XmlEnum("5024")]
    MissingNewTrackingNumber = 5024,

    [XmlEnum("5025")]
    MissingSendingShopOrderNumber = 5025,

    [XmlEnum("5026")]
    MissingOrderDetails = 5026,

    [XmlEnum("5027")]
    MissingOccasionCode = 5027,

    [XmlEnum("5028")]
    MissingTotalCostOfMerchandise = 5028,

    [XmlEnum("5029")]
    MissingOrderProductsInfo = 5029,

    [XmlEnum("5030")]
    MissingOrderProductsInfoDetails = 5030,

    [XmlEnum("5031")]
    MissingUnitsOfSingleProduct = 5031,

    [XmlEnum("5032")]
    MissingCostOfSingleProduct = 5032,

    [XmlEnum("5033")]
    MissingProductDescription = 5033,

    [XmlEnum("5034")]
    MissingOrderCaptureDate = 5034,

    [XmlEnum("5035")]
    MissingRecipientInfo = 5035,

    [XmlEnum("5036")]
    MissingRecipientPhoneNumber = 5036,

    [XmlEnum("5037")]
    MissingRecipientLastName = 5037,

    [XmlEnum("5038")]
    MissingRecipientFirstName = 5038,

    [XmlEnum("5039")]
    MissingRecipientAddress = 5039,

    [XmlEnum("5040")]
    MissingRecipientCity = 5040,

    [XmlEnum("5041")]
    MissingRecipientState = 5041,

    [XmlEnum("5042")]
    MissingRecipientZipCode = 5042,

    [XmlEnum("5043")]
    MissingRecipientCountryCode = 5043,

    [XmlEnum("5044")]
    MissingWireServiceCode = 5044,

    [XmlEnum("5045")]
    MissingBmtSequenceNumberOfOrder = 5045,

    [XmlEnum("5046")]
    MissingMessageText = 5046,

    [XmlEnum("5047")]
    MissingPrice = 5047,

    [XmlEnum("5048")]
    MissingVendorCxmlRequestOptions = 5048,

    [XmlEnum("5049")]
    MissingAtLeastOneElement = 5049,

    [XmlEnum("5050")]
    MissingStartDate = 5050,

    [XmlEnum("5051")]
    MissingEndDate = 5051,

    [XmlEnum("5052")]
    MissingAuditDate = 5052,

    [XmlEnum("5053")]
    MissingMessageDirection = 5053,

    [XmlEnum("5054")]
    MissingAuditOrderNumberType = 5054,

    [XmlEnum("5055")]
    MissingAuditOrderNumber = 5055,

    // CTOC Errors
    [XmlEnum("5300")]
    ProductDescriptionTooLongForCtoc = 5300,

    [XmlEnum("5301")]
    CardMessageTooLongForCtoc = 5301,

    [XmlEnum("5302")]
    SpecialInstructionTooLongForCtoc = 5302,

    [XmlEnum("5303")]
    RecipientFirstNameTooLongForCtoc = 5303,

    [XmlEnum("5304")]
    RecipientLastNameTooLongForCtoc = 5304,

    [XmlEnum("5305")]
    RecipientAttentionTooLongForCtoc = 5305,

    [XmlEnum("5306")]
    RecipientAddress1TooLongForCtoc = 5306,

    [XmlEnum("5307")]
    RecipientAddress2TooLongForCtoc = 5307,

    [XmlEnum("5308")]
    RecipientCityTooLongForCtoc = 5308,

    [XmlEnum("5309")]
    RecipientStateTooLongForCtoc = 5309,

    [XmlEnum("5310")]
    RecipientZipCodeTooLongForCtoc = 5310,

    [XmlEnum("5311")]
    RecipientCountryCodeTooLongForCtoc = 5311,

    [XmlEnum("5312")]
    RecipientPhoneNumberTooLongForCtoc = 5312,

    // Fresh Connection Errors
    [XmlEnum("5330")]
    ProductDescriptionTooLongForFreshConnection = 5330,

    [XmlEnum("5331")]
    CardMessageTooLongForFreshConnection = 5331,

    [XmlEnum("5332")]
    SpecialInstructionTooLongForFreshConnection = 5332,

    [XmlEnum("5333")]
    RecipientFirstNameTooLongForFreshConnection = 5333,

    [XmlEnum("5334")]
    RecipientLastNameTooLongForFreshConnection = 5334,

    [XmlEnum("5335")]
    RecipientAttentionTooLongForFreshConnection = 5335,

    [XmlEnum("5336")]
    RecipientAddress1TooLongForFreshConnection = 5336,

    [XmlEnum("5337")]
    RecipientAddress2TooLongForFreshConnection = 5337,

    [XmlEnum("5338")]
    RecipientCityTooLongForFreshConnection = 5338,

    [XmlEnum("5339")]
    RecipientStateTooLongForFreshConnection = 5339,

    [XmlEnum("5340")]
    RecipientZipCodeTooLongForFreshConnection = 5340,

    [XmlEnum("5341")]
    RecipientCountryCodeTooLongForFreshConnection = 5341,

    [XmlEnum("5342")]
    RecipientPhoneNumberTooLongForFreshConnection = 5342,

    // Bloomlink Errors
    [XmlEnum("5360")]
    ProductDescriptionTooLongForBloomlink = 5360,

    [XmlEnum("5361")]
    CardMessageTooLongForBloomlink = 5361,

    [XmlEnum("5362")]
    SpecialInstructionTooLongForBloomlink = 5362,

    [XmlEnum("5363")]
    RecipientFirstNameTooLongForBloomlink = 5363,

    [XmlEnum("5364")]
    RecipientLastNameTooLongForBloomlink = 5364,

    [XmlEnum("5365")]
    RecipientAttentionTooLongForBloomlink = 5365,

    [XmlEnum("5366")]
    RecipientAddress1TooLongForBloomlink = 5366,

    [XmlEnum("5367")]
    RecipientAddress2TooLongForBloomlink = 5367,

    [XmlEnum("5368")]
    RecipientCityTooLongForBloomlink = 5368,

    [XmlEnum("5369")]
    RecipientStateTooLongForBloomlink = 5369,

    [XmlEnum("5370")]
    RecipientZipCodeTooLongForBloomlink = 5370,

    [XmlEnum("5371")]
    RecipientCountryCodeTooLongForBloomlink = 5371,

    [XmlEnum("5372")]
    RecipientPhoneNumberTooLongForBloomlink = 5372,

    [XmlEnum("5373")]
    SignatureTooLongForAtlasOrder = 5373,

    // Account Info Issues
    [XmlEnum("6000")]
    UserNotAuthenticated = 6000,

    [XmlEnum("6001")]
    ShopSpecifiedInSecurityFragmentDoesNotExist = 6001,

    [XmlEnum("6002")]
    ShopCodeDoesNotExistInSystem = 6002,

    [XmlEnum("6003")]
    ShopNotActive = 6003,

    [XmlEnum("6004")]
    ShopDoesNotAcceptOrdersFromOtherShops = 6004,

    [XmlEnum("6005")]
    ShopMayNotUseFsiCommunication = 6005,

    // Data Not Found
    [XmlEnum("7000")]
    NoDataFound = 7000,

    [XmlEnum("7001")]
    DataInvalidContactSupport = 7001,

    [XmlEnum("7002")]
    NoShopsFoundMatchingCriteria = 7002,

    [XmlEnum("7003")]
    InformationOnAllShopsNotAvailable = 7003,

    [XmlEnum("7004")]
    NoMessagesFoundMatchingCriteria = 7004,

    // Wrong Value Passed
    [XmlEnum("8000")]
    RelatedOrderNotAccepted = 8000,

    [XmlEnum("8001")]
    RelatedOrderNotFound = 8001,

    [XmlEnum("8002")]
    SendingShopDoesNotExistInSystem = 8002,

    [XmlEnum("8003")]
    ReceivingShopDoesNotExistInSystem = 8003,

    [XmlEnum("8004")]
    FulfillingShopDoesNotExistInSystem = 8004,

    [XmlEnum("8005")]
    SendingShopNotDirectPayShop = 8005,

    [XmlEnum("8006")]
    FulfillingShopNotDirectPayShop = 8006,

    [XmlEnum("8007")]
    CutoffTimeNotAcceptable = 8007,

    [XmlEnum("8008")]
    ShopNotAvailableForDelivery = 8008,

    [XmlEnum("8009")]
    FulfillerMayNotSendPchgMessage = 8009,

    [XmlEnum("8010")]
    SendingShopCodeMismatchInSecurityFragment = 8010,

    [XmlEnum("8011")]
    MessageOnOrderCreatedFulfilledByOtherShops = 8011,

    [XmlEnum("8012")]
    UnsupportedSystemType = 8012,

    [XmlEnum("8013")]
    SenderSameAsReceiver = 8013,

    [XmlEnum("8014")]
    ReceiverNotSameAsFulfiller = 8014,

    [XmlEnum("8015")]
    NeitherSenderNorReceiverIsFulfiller = 8015,

    [XmlEnum("8016")]
    SenderSameAsFulfiller = 8016,

    [XmlEnum("8017")]
    ReceiverNot00800000 = 8017,

    [XmlEnum("8018")]
    FulfillerNot00800000 = 8018,

    [XmlEnum("8019")]
    OutboundRequestFulfillerMismatch = 8019,

    [XmlEnum("8020")]
    OrderMessageSenderMismatch = 8020,

    [XmlEnum("8021")]
    OrderMessageReceiverMismatch = 8021,

    [XmlEnum("8022")]
    OrderMessageFulfillerMismatch = 8022,

    [XmlEnum("8023")]
    RejectMessageNotByOrderInitiator = 8023,

    [XmlEnum("8024")]
    CancelMessageNotByFulfillingShop = 8024,

    [XmlEnum("8025")]
    OrderAlreadyInSystem = 8025,

    [XmlEnum("8026")]
    ShopCodeMismatchInSecuritySection = 8026,

    [XmlEnum("8027")]
    DenialMessageTimeout = 8027,

    [XmlEnum("8028")]
    OrderAlreadyRejectedOrCancelled = 8028,

    [XmlEnum("8029")]
    DenialMessageCancellationNotAvailable = 8029,

    [XmlEnum("8030")]
    SenderHasToBeOrderSenderOrFulfiller = 8030,

    [XmlEnum("8031")]
    ReceiverHasToBeOrderSenderOrFulfiller = 8031,

    [XmlEnum("8032")]
    ReceiverHasToBeSameAsOrderSender = 8032,
}
