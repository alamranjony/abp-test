using System;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.WireServices.Common;

public interface IWireServiceSyncOrderService
{
    Task PerformOrderSyncAsync(string wireServiceWorkerName, Func<Task<WireServiceOrderDto?>> func);
    Task PublishOrdersAsync();
    Task RejectWireServiceOrderAsync(Guid orderId, string message);
}
