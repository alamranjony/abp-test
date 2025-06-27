using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.Values;

public class ValueTypeAppService
    : CrudAppService<
        ValueType,
        ValueTypeDto,
        Guid,
        ValuePagedAndSortedResultRequestDto,
        CreateUpdateValueTypeDto
    >,
        IValueTypeAppService
{
    private readonly ISettingManager _settingManager;
    private const string Prefix = "ClientPortal";

    public ValueTypeAppService(
        IRepository<ValueType, Guid> repository,
        ISettingManager settingManager
    )
        : base(repository)
    {
        _settingManager = settingManager;

        GetPolicyName = ClientPortalPermissions.Values.Default;
        GetListPolicyName = ClientPortalPermissions.Values.Default;
        CreatePolicyName = ClientPortalPermissions.Values.Default;
        UpdatePolicyName = ClientPortalPermissions.Values.Default;
        DeletePolicyName = ClientPortalPermissions.Values.Default;
    }

    private static string NormalizeSorting(string? sorting)
    {
        if (string.IsNullOrWhiteSpace(sorting))
        {
            return nameof(ValueType.Name);
        }

        var parts = sorting.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var fieldName = parts[0].ToLower();
        var sortDirection = parts.Length > 1 ? parts[1].ToLower() : "asc";

        var mappedField = fieldName switch
        {
            "name" => nameof(ValueType.Name),
            "active" => nameof(ValueType.IsActive),
            _ => nameof(ValueType.Name),
        };

        return $"{mappedField} {sortDirection}";
    }

    [CustomAuthorize(
        ClientPortalPermissions.Values.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public override async Task<PagedResultDto<ValueTypeDto>> GetListAsync(
        ValuePagedAndSortedResultRequestDto input
    )
    {
        var query = await Repository.GetQueryableAsync();

        if (input.ValueTypeId != null)
        {
            query = query.Where(x => x.Id == input.ValueTypeId);
        }

        var totalCount = await query.CountAsync();

        query = query
            .OrderBy(NormalizeSorting(input.Sorting))
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var queryResult = await AsyncExecuter.ToListAsync(query);

        var valueTypeDtos = queryResult
            .Select(x =>
            {
                var valueTypeDto = ObjectMapper.Map<ValueType, ValueTypeDto>(x);
                return valueTypeDto;
            })
            .ToList();

        return new PagedResultDto<ValueTypeDto>(totalCount, valueTypeDtos);
    }

    public override async Task<ValueTypeDto> GetAsync(Guid id)
    {
        var valueTypeDto = await base.GetAsync(id);
        valueTypeDto.MappedValueTypeSettingName = (await GetValueTypeSettingMapping())
            .FirstOrDefault(e => e.Value == id.ToString())
            .Key;

        return valueTypeDto;
    }

    public override async Task<ValueTypeDto> CreateAsync(CreateUpdateValueTypeDto input)
    {
        await CheckCreatePolicyAsync();

        var valueTypeDto = await base.CreateAsync(input);
        await SetValueTypeSettingAsync(
            input.ValueTypeSettingParent,
            input.ValueTypeSettingChild,
            valueTypeDto.Id.ToString()
        );
        return valueTypeDto;
    }

    public override async Task<ValueTypeDto> UpdateAsync(Guid id, CreateUpdateValueTypeDto input)
    {
        await CheckUpdatePolicyAsync();

        var valueTypeDto = await base.UpdateAsync(id, input);
        await SetValueTypeSettingAsync(
            input.ValueTypeSettingParent,
            input.ValueTypeSettingChild,
            valueTypeDto.Id.ToString()
        );
        return valueTypeDto;
    }

    public async Task<ListResultDto<ValueTypeLookupDto>> GetValueTypeLookupAsync()
    {
        var valueTypeQueryable = await Repository.GetQueryableAsync();
        var valueTypes = await AsyncExecuter.ToListAsync(
            valueTypeQueryable.AsNoTracking().OrderBy(e => e.Name)
        );

        return new ListResultDto<ValueTypeLookupDto>(
            ObjectMapper.Map<List<ValueType>, List<ValueTypeLookupDto>>(valueTypes)
        );
    }

    public async Task<ValueTypeValueListMappingDto> GetValueTypeValueListMappingAsync()
    {
        var settingsType = typeof(Settings.ValueTypeSettings);
        var nestedClasses = settingsType.GetNestedTypes(BindingFlags.Public);

        Dictionary<string, List<string>> settingsDictionary = new();

        foreach (var nestedClass in nestedClasses)
        {
            var constantFields = nestedClass
                .GetFields(
                    BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy
                )
                .Where(e => e.IsLiteral && !e.IsInitOnly)
                .Select(e => e.Name)
                .OrderBy(c => c)
                .ToList();

            settingsDictionary[nestedClass.Name] = constantFields;
        }

        return new ValueTypeValueListMappingDto
        {
            ValueTypeValueListMapping = settingsDictionary.OrderBy(c => c.Key).ToDictionary(),
        };
    }

    private async Task<Dictionary<string, string?>> GetValueTypeSettingMapping()
    {
        var settingType = typeof(Settings.ValueTypeSettings);
        var nestedSettingTypes = settingType.GetNestedTypes(BindingFlags.Public);

        HashSet<string> validKeys = [];

        foreach (var nestedSettingType in nestedSettingTypes)
        {
            var publicFields = nestedSettingType
                .GetFields(
                    BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy
                )
                .Where(e => e.IsLiteral && !e.IsInitOnly)
                .Select(e => e.GetRawConstantValue()?.ToString())
                .Where(e => e is not null)
                .ToList();

            validKeys.UnionWith(publicFields!);
        }

        var settings = await _settingManager.GetAllForCurrentTenantAsync();

        return settings
            .Where(e => validKeys.Contains(e.Name))
            .ToDictionary(e => e.Name, e => e.Value);
    }

    private async Task SetValueTypeSettingAsync(
        string? parentName,
        string? childName,
        string? valueTypeId
    )
    {
        var key = $"{Prefix}.{parentName}.{childName}";
        var settings = await _settingManager.GetAllForCurrentTenantAsync();
        var existedSetting = settings.FirstOrDefault(e =>
            e.Name.Contains(Prefix) && e.Value == valueTypeId
        );

        if (existedSetting is not null)
            await _settingManager.SetForCurrentTenantAsync(existedSetting.Name, null);

        if (string.IsNullOrEmpty(parentName) || string.IsNullOrEmpty(childName))
            return;

        await _settingManager.SetForCurrentTenantAsync(key, valueTypeId);
    }
}
