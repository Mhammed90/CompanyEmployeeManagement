using System.Text.Json;
using CompanyEmployees.Presentation.ActionFilters;
using CompanyEmployees.Presentation.ModelBinders;
using Entities.Exceptions;
using Marvin.Cache.Headers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Service.Contracts;
using Shared.DataTransferObjects;
using Shared.RequestFeatures;

namespace CompanyEmployees.Presentation.Controllers;

[Route("api/companies")]
[ApiController]
[ResponseCache(CacheProfileName = "120SecondsDuration")]
[ApiExplorerSettings(GroupName = "v1")] 

public class CompaniesController : ApiControllerBase
{
    private readonly IServiceManager _serviceManager;

    public CompaniesController(IServiceManager serviceManager)
    {
        this._serviceManager = serviceManager;
    }

    // [HttpOptions]
    // public IActionResult GetCompaniesOptions()
    // {
    //     Response.Headers.Add("Allow", "GET, OPTIONS, POST");
    //     return Ok();
    // }

    [HttpGet(Name = "GetCompanies")]
    // [Authorize(Roles = "Manager")]  // Temporarily disabled for testing
    public async Task<IActionResult> GetAllCompanies([FromQuery] CompanyParameters companyParameters, bool trackChanges)
    {
        var pagedResponse =
            await _serviceManager.CompanyService.GetAllCompaniesAsync(companyParameters, trackChanges: false);
        var pagedResult = pagedResponse.Result;
        Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(pagedResult.metaData));
        return Ok(pagedResult.companies);
    }

    [HttpGet("{companyId:guid}", Name = "CompanyById")]
    [HttpCacheExpiration(CacheLocation = CacheLocation.Public, MaxAge = 60)]
    [HttpCacheValidation(MustRevalidate = false)]
    public async Task<IActionResult> GetCompanyById(Guid companyId)
    {
        var response = await _serviceManager.CompanyService.GetCompanyAsync(companyId, trackChanges: true);
        if (response.Success == false)
            return ProcessError(response);
        return Ok(response.Result);
    }


    [HttpPost]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> CreateCompany([FromBody] CompanyForCreationDto company)
    {
        var createdCompany = await _serviceManager.CompanyService.CreateCompanyAsync(company);
        if (createdCompany.Success == false)
            return ProcessError(createdCompany);
        return CreatedAtRoute("CompanyById", new { CompanyId = createdCompany.Result.Id },
            createdCompany.Result);
    }

    [HttpGet("collection/({ids})", Name = "CompanyCollection")]
    public async Task<IActionResult> GetCompanyCollection([ModelBinder(BinderType =
            typeof(ArrayModelBinder))]
        IEnumerable<Guid> ids)
    {
        var companiesResponse = await _serviceManager.CompanyService.GetByIdsAsync(ids, trackChanges: false);

        if (companiesResponse.Success == false)
            return ProcessError(companiesResponse);

        return Ok(companiesResponse.Result);
    }

    [HttpPost("collection")]
    public async Task<IActionResult> CreateCompanyCollection(
        [FromBody] IEnumerable<CompanyForCreationDto> companyCollection)
    {
        var result =
            await _serviceManager.CompanyService.CreateCompanyCollectionAsync(companyCollection);
        if (result.Success == false)
            return ProcessError(result);
        return CreatedAtRoute("CompanyCollection", new { result.Result.ids },
            result.Result.companies);
    }

    [HttpDelete("{companyId:guid}")]
    public async Task<IActionResult> DeleteCompany(Guid companyId)
    {
        var response = await _serviceManager.CompanyService.DeleteCompanyAsync(companyId, trackChanges: false);
        if (response.Success == false)
            return ProcessError(response);
        return NoContent();
    }

    [HttpPut("{companyId:guid}")]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    public async Task<IActionResult> UpdateCompany(Guid companyId, CompanyForUpdateDto company)
    {
        var response = await _serviceManager.CompanyService.UpdateCompanyAsync(companyId, company, trackChanges: true);
        if (response.Success == false)
            return ProcessError(response);
        return NoContent();
    }
}