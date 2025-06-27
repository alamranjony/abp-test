using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Shops;

namespace MAS.FloraFire.ClientPortal.IRepositories;

public interface IShopBatchRepository
{
    Task ProcessShopSyncAsync(
        List<Shop> shopsToInsert,
        List<Shop> shopsToUpdate,
        WireService wireService
    );
}
