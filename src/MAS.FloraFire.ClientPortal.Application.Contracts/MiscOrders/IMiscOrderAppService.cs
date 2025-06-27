using System;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.MiscOrders;

public interface IMiscOrderAppService
    : ICrudAppService<MiscOrderDto, Guid, GetMiscOrderListDto, CreateUpdateMiscOrderDto> { }
