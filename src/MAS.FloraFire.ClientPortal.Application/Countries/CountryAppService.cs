using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Countries;

public class CountryAppService : ApplicationService, ICountryAppService
{
    #region Fields

    private readonly IRepository<Country> _countryRepository;

    #endregion

    #region Ctor

    public CountryAppService(IRepository<Country> countryRepository)
    {
        _countryRepository = countryRepository;
    }

    #endregion

    #region Methods

    public async Task<CountryDto> GetAsync(Guid id)
    {
        var queryResult = await _countryRepository.FindAsync(x => x.Id == id);
        if (queryResult == null)
        {
            throw new EntityNotFoundException(typeof(Country), id);
        }

        var countryDto = ObjectMapper.Map<Country, CountryDto>(queryResult);
        return countryDto;
    }

    public async Task<ListResultDto<CountryDto>> GetListAsync()
    {
        var countryQueryable = await _countryRepository.GetQueryableAsync();
        var countries = await AsyncExecuter.ToListAsync(
            countryQueryable.AsNoTracking().OrderBy(c => c.Name)
        );

        return new ListResultDto<CountryDto>(
            ObjectMapper.Map<List<Country>, List<CountryDto>>(countries.ToList())
        );
    }

    public async Task<CountryDto> FromCountryCode(string countryCode)
    {
        var country = await _countryRepository.FirstOrDefaultAsync(x =>
            x.TwoLetterIsoCode == countryCode
        );

        if (country == null)
            throw new EntityNotFoundException(typeof(Country), countryCode);

        return ObjectMapper.Map<Country, CountryDto>(country);
    }

    public async Task<ListResultDto<CountryLookupDto>> GetCountryLookupAsync()
    {
        var countryQueryable = await _countryRepository.GetQueryableAsync();
        var countries = await AsyncExecuter.ToListAsync(
            countryQueryable.AsNoTracking().OrderBy(c => c.Name)
        );

        return new ListResultDto<CountryLookupDto>(
            ObjectMapper.Map<List<Country>, List<CountryLookupDto>>(countries)
        );
    }

    public async Task<List<CountryDto>> GetByIdsAsync(Guid[] ids)
    {
        if (ids == null || ids.Length == 0)
            return new List<CountryDto>();

        var countryQueryable = await _countryRepository.GetQueryableAsync();
        var countries = await AsyncExecuter.ToListAsync(
            countryQueryable.AsNoTracking().Where(c => ids.Contains(c.Id)).OrderBy(c => c.Name)
        );

        var countryDtos = ObjectMapper.Map<List<Country>, List<CountryDto>>(countries);

        return countryDtos;
    }

    public async Task<List<CountryDto>> GetByCountryCodesAsync(string[] countryCodes)
    {
        if (countryCodes == null || countryCodes.Length == 0)
            return new List<CountryDto>();

        var countries = await _countryRepository.GetListAsync(c =>
            countryCodes.Contains(c.TwoLetterIsoCode)
        );

        var countryDtos = ObjectMapper.Map<List<Country>, List<CountryDto>>(countries);

        return countryDtos.OrderBy(c => c.Name).ToList();
    }

    public async Task<List<CountryDto>> GetByCountryNamesAsync(List<string> countryNames)
    {
        if (countryNames.Count <= 0)
            return new List<CountryDto>();

        var countries = await _countryRepository.GetListAsync(c => countryNames.Contains(c.Name));

        var countryDtos = ObjectMapper.Map<List<Country>, List<CountryDto>>(countries);

        return countryDtos.OrderBy(c => c.Name).ToList();
    }

    public async Task<CountryDto?> GetCountryDtoByTwoOrThreeLettersIsoCodeAsync(string isoCode)
    {
        var country = await _countryRepository.FirstOrDefaultAsync(e =>
            e.TwoLetterIsoCode == isoCode || e.ThreeLetterIsoCode == isoCode
        );

        return ObjectMapper.Map<Country?, CountryDto?>(country);
    }

    public async Task<List<CountryDto>> GetCountryDtosByTwoOrThreeLettersIsoCodesAsync(
        string[] isoCodes
    )
    {
        var query = await _countryRepository.GetQueryableAsync();
        query = query
            .AsNoTracking()
            .Where(e =>
                isoCodes.Contains(e.TwoLetterIsoCode) || isoCodes.Contains(e.ThreeLetterIsoCode)
            )
            .OrderBy(c => c.Name);

        var countries = await query.ToListAsync();

        return ObjectMapper.Map<List<Country>, List<CountryDto>>(countries);
    }

    #endregion
}
