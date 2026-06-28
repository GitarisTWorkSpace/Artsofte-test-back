using Domain.Entities;

namespace Api.Services;

public interface IAccountSignInService
{
    Task SignInAsync(HttpContext httpContext, User user);
}
