using Microsoft.AspNetCore.Identity;
using Shared.DataTransferObjects;

namespace Service.Contracts;

public interface IAuthenticationService
{
    Task<IdentityResult> RegisterAsync(UserForRegistrationDto userForRegistrationDto);
    Task<bool> ValideUserAsync(UserForAuthenticationDto userForAuth);
    Task<TokenDto> CreateTokenAsync(bool populateExp);
    Task<TokenDto> RefreshToken(TokenDto tokenDto);
}