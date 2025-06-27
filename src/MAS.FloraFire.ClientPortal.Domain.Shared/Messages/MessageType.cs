namespace MAS.FloraFire.ClientPortal.Messages;

public enum MessageType
{
    //Bloomnet
    BN_Inquiry = 0,
    BN_AcknowledgeOrder,
    BN_CancelOrder,
    BN_ConfirmCancel,
    BN_DenyCancel,
    BN_DeliveryConfirmation,
    BN_DeliveryOut,
    BN_PriceChange,
    BN_RespondChange,
    BN_RejectOrder,
    BN_DisputeOrder,
    BN_ConfirmDispute,
    BN_DenyDispute,
    BN_RescindDispute,

    //FTD
    FTD_AskMessage = 50,
    FTD_GeneralMessage,
    FTD_AnswerMessage,
    FTD_CancelOrder,
    FTD_ConfirmCancel,
    FTD_DenyCancel,
    FTD_RejectOrder,

    //Teleflora
    TF_Inquiry = 100,
    TF_CancelOrder,
    TF_GeneralMessage,
    TF_PriceChange,
    TF_RejectOrder,

    //FSN
    FSN_RejectOrder = 150,
    FSN_ConfirmDelivery,

    //MAS Direct
    MAS_Inquiry = 200,
    MAS_GeneralMessage,
    MAS_CancelOrder,
    MAS_PriceAdjustment,
    MAS_DeliveryOut,
    MAS_DeliveryConfirmation,
}
