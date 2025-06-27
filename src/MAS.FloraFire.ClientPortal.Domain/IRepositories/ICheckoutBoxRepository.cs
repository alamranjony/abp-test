using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.IRepositories;

public interface ICheckoutBoxRepository
{
    Task<List<Dictionary<string, object>>> GetCheckOutBoxListAsync(List<Guid> stores);
}
