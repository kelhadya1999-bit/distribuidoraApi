using Microsoft.AspNetCore.Identity;

namespace DistribuidoraApi.Services
{
    public interface ITokenService
    {
        (string Token, DateTime Expira) CrearToken(IdentityUser usuario, IList<string> roles);
    }
}