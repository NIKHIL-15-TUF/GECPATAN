using System.Net;
using GECPatan.Web.Services.Uploads;
using System.Net.Http.Json;
using System.Text.Json;
using GECPatan.Web.Models;

namespace GECPatan.Web.Services
{
    public class PrincipalApiService : IPrincipalApiService
    {
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

        private readonly HttpClient _http;
        private readonly ILogger<PrincipalApiService> _logger;
        private readonly IUploadUrlResolver _uploads;

        public PrincipalApiService(HttpClient http, ILogger<PrincipalApiService> logger, IUploadUrlResolver uploads)
        {
            _uploads = uploads;
            _http = http;
            _logger = logger;
        }

        public async Task<PrincipalViewModel?> GetPrincipalAsync(CancellationToken ct = default)
        {
            try
            {
                using var response = await _http.GetAsync("api/principal", ct);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return null;                       // no active principal

                response.EnsureSuccessStatusCode();

                var vm = await response.Content.ReadFromJsonAsync<PrincipalViewModel>(JsonOpts, ct);
                if (vm != null)
                {
                    vm.PhotoPath = _uploads.ResolveOrNull(vm.PhotoPath);   // /uploads/* is served by Admin
                    foreach (var s in vm.DynamicSections)
                    {
                        s.FilePath = _uploads.ResolveOrNull(s.FilePath);
                        s.HtmlContent = _uploads.ResolveHtml(s.HtmlContent);
                        foreach (var f in s.Files) f.FilePath = _uploads.Resolve(f.FilePath);
                    }
                }
                return vm;
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load principal from the API.");
                return null;
            }
        }
    }
}
