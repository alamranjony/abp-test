using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Recipients;

namespace MAS.FloraFire.ClientPortal.WireServices.Common;

public class WireServiceOrderDto
{
    public List<OrderDto> OrderDtos { get; set; } = [];
    public Dictionary<OrderDto, List<SubOrderDto>> OrderSubOrderMap { get; set; } = [];
    public List<WireServiceSenderDto> WireServiceSenderDtos { get; set; } = [];
    public List<RecipientDto> RecipientDtos { get; set; } = [];
    public List<DeliveryDetailsDto> DeliveryDetailsDtos { get; set; } = [];
    public List<WireServiceOrderAdditionalDataDto> WireServiceOrderAdditionalDataDtos { get; set; } =
        [];

    public void Deconstruct(
        out List<OrderDto> orderDtos,
        out Dictionary<OrderDto, List<SubOrderDto>> orderSubOrderMap,
        out List<WireServiceSenderDto> wireServiceSenderDtos,
        out List<RecipientDto> recipientDtos,
        out List<DeliveryDetailsDto> deliveryDetailsDtos,
        out List<WireServiceOrderAdditionalDataDto> wireServiceOrderAdditionalDataDtos
    )
    {
        orderDtos = OrderDtos;
        orderSubOrderMap = OrderSubOrderMap;
        wireServiceSenderDtos = WireServiceSenderDtos;
        recipientDtos = RecipientDtos;
        deliveryDetailsDtos = DeliveryDetailsDtos;
        wireServiceOrderAdditionalDataDtos = WireServiceOrderAdditionalDataDtos;
    }
}
