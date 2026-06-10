using AutoMapper;
using Contracts;
using Entities.Exceptions;
using Entities.Models;
using Service.Contracts;
using Shared.DataTransferObjects;
using Shared.RequestFeatures;

namespace Service;

internal sealed class CompanyService : ICompanyService
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ILoggerManager _logger;
    private readonly IMapper _mapper;

    public CompanyService(IRepositoryManager repositoryManager, ILoggerManager logger, IMapper mapper)
    {
        _repositoryManager = repositoryManager;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<ApiOkResponse<(IEnumerable<CompanyDto> companies, MetaData metaData)>> GetAllCompaniesAsync(CompanyParameters companyParameters,
        bool trackChanges)
    {
        var companiesWithMetaDate = await _repositoryManager.Company.GetAllCompaniesAsync(companyParameters, trackChanges);

        var companiesDto = _mapper.Map<IEnumerable<CompanyDto>>(companiesWithMetaDate);
        return new ApiOkResponse<(IEnumerable<CompanyDto> companies, MetaData metaData)>((companiesDto, companiesWithMetaDate.MetaData));
    }

    public async Task<ApiOkResponse<CompanyDto>> GetCompanyAsync(Guid companyId, bool trackChanges)
    {
        var company = await GetCompanyAndCheckIfItExists(companyId, trackChanges);
        var companyDto = _mapper.Map<CompanyDto>(company);
        return new ApiOkResponse<CompanyDto>(companyDto);
    }

    public async Task<ApiOkResponse<CompanyDto>> CreateCompanyAsync(CompanyForCreationDto company)
    {
        var companyEntity = _mapper.Map<Company>(company);
        _repositoryManager.Company.CreateCompany(companyEntity);
        await _repositoryManager.SaveAsync();
        var companyDto = _mapper.Map<CompanyDto>(companyEntity);
        return new ApiOkResponse<CompanyDto>(companyDto);
    }

    public async Task<ApiOkResponse<IEnumerable<CompanyDto>>> GetByIdsAsync(IEnumerable<Guid> ids, bool trackChanges)
    {
        if (ids is null)
            throw new IdParametersBadRequestException();
        var companyEntities = await _repositoryManager.Company.GetByIdsAsync(ids, trackChanges);
        if (ids.Count() != companyEntities.Count())
            throw new CollectionByIdsBadRequestException();
        var companiesToReturn = _mapper.Map<IEnumerable<CompanyDto>>(companyEntities);
        return new ApiOkResponse<IEnumerable<CompanyDto>>(companiesToReturn);
    }

    public async Task<ApiOkResponse<(IEnumerable<CompanyDto> companies, string ids)>> CreateCompanyCollectionAsync
        (IEnumerable<CompanyForCreationDto> companyCollection)
    {
        if (companyCollection is null)
            throw new CompanyCollectionBadRequest();

        var companyEntities = _mapper.Map<IEnumerable<Company>>(companyCollection);
        foreach (var company in companyEntities)
        {
            _repositoryManager.Company.CreateCompany(company);
        }

        await _repositoryManager.SaveAsync();

        var companyCollectionToReturn =
            _mapper.Map<IEnumerable<CompanyDto>>(companyEntities);
        var ids = string.Join(",", companyCollectionToReturn.Select(c => c.Id));

        return new ApiOkResponse<(IEnumerable<CompanyDto> companies, string ids)>((companyCollectionToReturn, ids));
    }

    public async Task<ApiOkResponse<object?>> DeleteCompanyAsync(Guid companyId, bool trackChanges)
    {
        var company = await GetCompanyAndCheckIfItExists(companyId, trackChanges);

        _repositoryManager.Company.DeleteCompany(company);
        await _repositoryManager.SaveAsync();
        return new ApiOkResponse<object?>(null);
    }

    public async Task<ApiOkResponse<CompanyDto>> UpdateCompanyAsync(Guid companyId, CompanyForUpdateDto company, bool trackChanges)
    {
        var companyEntity = await GetCompanyAndCheckIfItExists(companyId, trackChanges);
        _mapper.Map(company, companyEntity);
        await _repositoryManager.SaveAsync();
        var companyDto = _mapper.Map<CompanyDto>(companyEntity);
        return new ApiOkResponse<CompanyDto>(companyDto);
    }


    private async Task<Company> GetCompanyAndCheckIfItExists(Guid id, bool trackChanges)
    {
        var company = await _repositoryManager.Company.GetCompanyAsync(id, trackChanges);
        if (company is null)
            throw new CompanyNotFoundException(id);
        return company;
    }
}