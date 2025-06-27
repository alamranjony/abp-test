using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.CheckInOuts;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Payrolls
{
    public class PayrollService
        : CrudAppService<
            CheckInOut,
            CheckInOutDto,
            Guid,
            GetCheckInOutListDto,
            CreateUpdateCheckInOutDto
        >,
            IPayrollService
    {
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IRepository<Value> _valueRepository;
        private readonly IRepository<Store> _storeRepository;

        public PayrollService(
            IRepository<CheckInOut, Guid> repository,
            IRepository<Employee> employeeRepository,
            IRepository<Value> valueRepository,
            IRepository<Store> storeRepository
        )
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.Payrolls.Default;
            GetListPolicyName = ClientPortalPermissions.Payrolls.Default;
            CreatePolicyName = ClientPortalPermissions.Payrolls.ClockOthersInOut;

            _employeeRepository = employeeRepository;
            _valueRepository = valueRepository;
            _storeRepository = storeRepository;
        }

        [CustomAuthorize(
            ClientPortalPermissions.Payrolls.Default,
            ClientPortalPermissions.Payrolls.Export
        )]
        public override async Task<PagedResultDto<CheckInOutDto>> GetListAsync(
            GetCheckInOutListDto input
        )
        {
            var query = await Repository.GetQueryableAsync();
            query = query.Where(c => c.IsClosed);
            if (input.StartDate != null)
                query = query.Where(c => c.CurrentTime.Date >= input.StartDate.Value.Date);

            if (input.EndDate != null)
                query = query.Where(c => c.CheckoutTime.Value.Date <= input.EndDate.Value.Date);
            if (!input.EmployeeId.IsNullOrEmpty())
                query = query.Where(c => c.EmployeeId == input.EmployeeId);
            if (input.Stores.Count > 0)
                query = query.Where(c => input.Stores.Contains(c.ShopId));

            var totalCount = await query.CountAsync();
            if (
                !input.Sorting.IsNullOrWhiteSpace()
                && input.Sorting.Contains("checkinTime", StringComparison.OrdinalIgnoreCase)
            )
            {
                input.Sorting = input.Sorting.Replace(
                    "checkinTime",
                    "CurrentTime",
                    StringComparison.OrdinalIgnoreCase
                );
            }
            query = query
                .OrderByIf<CheckInOut, IQueryable<CheckInOut>>(
                    !input.Sorting.IsNullOrWhiteSpace(),
                    input.Sorting
                )
                .PageBy(input.SkipCount, input.MaxResultCount);
            var queryResult = await AsyncExecuter.ToListAsync(query);

            var employees = (await _employeeRepository.GetQueryableAsync()).Where(c =>
                queryResult.Select(x => x.EmployeeId).Distinct().ToArray().Contains(c.EmployeeId)
            );
            var departments = (await _valueRepository.GetQueryableAsync()).Where(c =>
                queryResult.Select(x => x.DepartmentId).Distinct().ToArray().Contains(c.Id)
            );
            var shops = (await _storeRepository.GetQueryableAsync()).Where(c =>
                queryResult.Select(x => x.ShopId).Distinct().ToArray().Contains(c.Id)
            );

            var checkInOutDtos = queryResult
                .Select(x =>
                {
                    var checkInOutDto = ObjectMapper.Map<CheckInOut, CheckInOutDto>(x);
                    var employee = employees?.FirstOrDefault(c =>
                        c.EmployeeId == checkInOutDto.EmployeeId
                    );
                    checkInOutDto.DisplayName = employee?.DisplayName ?? "";
                    var department = departments?.FirstOrDefault(c =>
                        c.Id == checkInOutDto.DepartmentId
                    );
                    checkInOutDto.DepartmentName = department?.Name ?? "";
                    var shop = shops?.FirstOrDefault(c => c.Id == checkInOutDto.ShopId);
                    checkInOutDto.StoreName = shop?.StoreName ?? "";
                    checkInOutDto.StoreCode = shop?.StoreCode ?? string.Empty;

                    return checkInOutDto;
                })
                .ToList();

            return new PagedResultDto<CheckInOutDto>(totalCount, checkInOutDtos);
        }

        [Authorize(ClientPortalPermissions.Payrolls.Import)]
        public async Task ImportAsync(List<CheckInOutDto> checkoutList)
        {
            var departments = (await _valueRepository.GetQueryableAsync()).Where(c =>
                checkoutList.Select(x => x.DepartmentName).Distinct().ToArray().Contains(c.Name)
            );
            var shops = (await _storeRepository.GetQueryableAsync()).Where(c =>
                checkoutList.Select(x => x.StoreCode).Distinct().ToArray().Contains(c.StoreCode)
            );

            var checkInOuts = checkoutList
                .Select(x =>
                {
                    var checkInOut = ObjectMapper.Map<CheckInOutDto, CheckInOut>(x);
                    checkInOut.IsCheckIn = true;
                    checkInOut.IsCheckOut = true;
                    checkInOut.IsClosed = true;
                    checkInOut.CurrentTime = checkInOut.CurrentTime.ToUniversalTime();
                    checkInOut.CheckoutTime = checkInOut.CheckoutTime.Value.ToUniversalTime();
                    var department = departments?.FirstOrDefault(c => c.Name == x.DepartmentName);
                    if (department != null)
                        checkInOut.DepartmentId = department.Id;
                    var shop = shops?.FirstOrDefault(c => c.StoreCode == x.StoreCode);
                    if (shop != null)
                        checkInOut.ShopId = shop.Id;
                    return checkInOut;
                })
                .ToList();

            await Repository.InsertManyAsync(checkInOuts);
        }
    }
}
