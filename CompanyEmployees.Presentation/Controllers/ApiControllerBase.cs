using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Entities.ErrorModel;

namespace CompanyEmployees.Presentation.Controllers;

[ApiController]
public class ApiControllerBase : ControllerBase
{
    protected IActionResult ProcessError(ApiBaseResponse baseResponse)
    {
        return baseResponse switch
        {
            ApiNotFoundResponse notFoundResponse => NotFound(new ErrorDetails
            {
                Message = notFoundResponse.Message,
                StatusCode = StatusCodes.Status404NotFound
            }),
            ApiBadRequestResponse badRequestResponse => BadRequest(new ErrorDetails
            {
                Message = badRequestResponse.Message,
                StatusCode = StatusCodes.Status400BadRequest
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new ErrorDetails
            {
                Message = "An unexpected error occurred.",
                StatusCode = StatusCodes.Status500InternalServerError
            })
        };
    }
}