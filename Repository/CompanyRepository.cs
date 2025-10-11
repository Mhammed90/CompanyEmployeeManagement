using Contracts;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Shared.RequestFeatures;

namespace Repository;

public class CompanyRepository : RepositoryBase<Company>, ICompanyRepository
{
    public CompanyRepository(RepositoryContext repositoryContext) : base(repositoryContext)
    {
    }


    public async Task<PagedList<Company>> GetAllCompaniesAsync(CompanyParameters companyParameters, bool trackChanges)
    {
        var companies = await FindAll(trackChanges)
            // .Include(c => c.Employees)
            .OrderBy(c => c.Name)
            .Skip(  (companyParameters.PageNumber - 1)*companyParameters.PageSize)
            .Take(companyParameters.PageSize)
            .ToListAsync();
        var count = await FindAll(trackChanges).CountAsync();
        return new PagedList<Company>(companies, count, companyParameters.PageNumber, companyParameters.PageSize);
    }


    public async Task<Company> GetCompanyAsync(Guid companyId, bool trackChanges)
        => await FindByCondition(c => c.Id.Equals(companyId), trackChanges).Include(c => c.Employees)
            .SingleOrDefaultAsync();

    public void CreateCompany(Company company)
        => Create(company);

    public async Task<IEnumerable<Company>> GetByIdsAsync(IEnumerable<Guid> ids, bool trackChanges) =>
        await FindByCondition(c => ids.Contains(c.Id), trackChanges)
            .Include(c => c.Employees).OrderBy(c => c.Name).ToListAsync();

    public void DeleteCompany(Company company) => Delete(company);
}