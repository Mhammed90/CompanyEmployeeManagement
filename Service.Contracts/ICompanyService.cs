using Shared.DataTransferObjects;
using Shared.RequestFeatures;
namespace Service.Contracts;

public interface ICompanyService
{
    Task<ApiOkResponse<(IEnumerable<CompanyDto> companies, MetaData metaData)>> GetAllCompaniesAsync(
        CompanyParameters companyParameters, bool trackChanges);

    Task<ApiOkResponse<CompanyDto>> GetCompanyAsync(Guid companyId, bool trackChanges);
    Task<ApiOkResponse<CompanyDto>> CreateCompanyAsync(CompanyForCreationDto company);
    Task<ApiOkResponse<IEnumerable<CompanyDto>>> GetByIdsAsync(IEnumerable<Guid> ids, bool trackChanges);

    Task<ApiOkResponse<(IEnumerable<CompanyDto> companies, string ids)>> CreateCompanyCollectionAsync
        (IEnumerable<CompanyForCreationDto> companyCollection);

    Task<ApiOkResponse<object?>> DeleteCompanyAsync(Guid companyId, bool trackChanges);
    Task<ApiOkResponse<CompanyDto>> UpdateCompanyAsync(Guid companyId, CompanyForUpdateDto company, bool trackChanges);
}