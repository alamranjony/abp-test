using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Values
{
    public class ValueAppService
        : CrudAppService<
            Value,
            ValueDto,
            Guid,
            ValuePagedAndSortedResultRequestDto,
            CreateUpdateValueDto
        >,
            IValueAppService
    {
        private readonly IRepository<ValueType> _typeRepository;

        public ValueAppService(
            IRepository<Value, Guid> repository,
            IRepository<ValueType> typeRepository
        )
            : base(repository)
        {
            _typeRepository = typeRepository;

            GetPolicyName = ClientPortalPermissions.Values.Default;
            GetListPolicyName = ClientPortalPermissions.Values.Default;
            CreatePolicyName = ClientPortalPermissions.Values.Default;
            UpdatePolicyName = ClientPortalPermissions.Values.Default;
            DeletePolicyName = ClientPortalPermissions.Values.Default;
        }

        private static string NormalizeSorting(string sorting)
        {
            if (sorting.IsNullOrEmpty())
            {
                return $"Value.{nameof(Value.DisplayOrder)}";
            }

            if (sorting.Contains("valueName", StringComparison.OrdinalIgnoreCase))
            {
                return sorting.Replace(
                    "valueName",
                    "value.Name",
                    StringComparison.OrdinalIgnoreCase
                );
            }

            return $"Value.{sorting}";
        }

        public override async Task<ValueDto> GetAsync(Guid id)
        {
            var queryable = await Repository.GetQueryableAsync();

            var query =
                from Value in queryable
                join valueType in await _typeRepository.GetQueryableAsync()
                    on Value.ValueTypeId equals valueType.Id
                where Value.Id == id
                select new { Value, valueType };

            var queryResult = await AsyncExecuter.FirstOrDefaultAsync(query);
            if (queryResult == null)
            {
                throw new EntityNotFoundException(typeof(Value), id);
            }

            var valueDto = ObjectMapper.Map<Value, ValueDto>(queryResult.Value);
            valueDto.ValueType = queryResult.valueType.Name;
            return valueDto;
        }

        [CustomAuthorize(
            ClientPortalPermissions.Values.Default,
            ClientPortalPermissions.Orders.CreateAndEdit
        )]
        public override async Task<PagedResultDto<ValueDto>> GetListAsync(
            ValuePagedAndSortedResultRequestDto input
        )
        {
            var queryable = await Repository.GetQueryableAsync();

            var query =
                from Value in queryable
                join valueType in await _typeRepository.GetQueryableAsync()
                    on Value.ValueTypeId equals valueType.Id
                select new { Value, valueType };

            if (input.ValueTypeId != null)
            {
                query = query.Where(x => x.Value.ValueTypeId == input.ValueTypeId);
            }

            var totalCount = await query.CountAsync();

            query = query
                .OrderBy(NormalizeSorting(input.Sorting))
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount);

            var queryResult = await AsyncExecuter.ToListAsync(query);

            var valueDtos = queryResult
                .Select(x =>
                {
                    var valueDto = ObjectMapper.Map<Value, ValueDto>(x.Value);
                    valueDto.ValueType = x.valueType.Name;
                    return valueDto;
                })
                .ToList();

            return new PagedResultDto<ValueDto>(totalCount, valueDtos);
        }

        public override async Task DeleteAsync(Guid id)
        {
            await CheckDeletePolicyAsync();

            var value = await Repository.GetAsync(id);
            if (value != null)
            {
                value.IsDeleted = true;
                await Repository.UpdateAsync(value);
            }
        }

        public async Task<List<ValueDto>> GetAllValuesAsync()
        {
            var valuesQueryable = await Repository.GetQueryableAsync();
            var values = await AsyncExecuter.ToListAsync(
                valuesQueryable.AsNoTracking().OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
            );

            return values.Select(x => ObjectMapper.Map<Value, ValueDto>(x)).ToList();
        }

        public async Task<List<ValueDto>> GetValuesByValueTypeIdAsync(Guid? valueTypeId)
        {
            if (valueTypeId is null)
                return new List<ValueDto> { };

            var valueQueryable = await Repository.GetQueryableAsync();
            var values = await AsyncExecuter.ToListAsync(
                valueQueryable
                    .AsNoTracking()
                    .Where(c => c.ValueTypeId == valueTypeId)
                    .OrderBy(c => c.DisplayOrder)
                    .ThenBy(c => c.Name)
            );

            return values.Select(x => ObjectMapper.Map<Value, ValueDto>(x)).ToList();
        }
    }
}
