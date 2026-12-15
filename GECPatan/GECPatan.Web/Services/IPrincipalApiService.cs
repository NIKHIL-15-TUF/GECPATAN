using GECPatan.Web.Models;

namespace GECPatan.Web.Services
{
    public interface IPrincipalApiService
    {
        /// <summary>Current active principal, or null if none / API unavailable.</summary>
        Task<PrincipalViewModel?> GetPrincipalAsync(CancellationToken ct = default);
    }
}
