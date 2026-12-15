using System.Net;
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

        public PrincipalApiService(HttpClient http, ILogger<PrincipalApiService> logger)
        {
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
                    vm.PhotoPath = ToAbsoluteUrl(vm.PhotoPath);   // relative path would resolve against the Web host -> 404
                    foreach (var s in vm.DynamicSections)
                    {
                        s.FilePath = ToAbsoluteUrl(s.FilePath);
                        s.HtmlContent = AbsolutizeHtml(s.HtmlContent);
                        foreach (var f in s.Files) f.FilePath = ToAbsoluteUrl(f.FilePath) ?? string.Empty;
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

        // Rich-text sections come from the editor with site-relative links such as src="/uploads/x.png".
        // Point images (src) and uploaded files (href="/uploads/...") at the Api host so they don't 404 on Web.
        private static readonly System.Text.RegularExpressions.Regex HtmlUrlRx = new(
            "(?<attr>src|href)=\"(?<url>/(?!/)[^\"]*)\"",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        private string? AbsolutizeHtml(string? html)
        {
            if (string.IsNullOrWhiteSpace(html) || _http.BaseAddress == null) return html;
            return HtmlUrlRx.Replace(html, m =>
            {
                var attr = m.Groups["attr"].Value;
                var url = m.Groups["url"].Value;
                if (attr.Equals("href", StringComparison.OrdinalIgnoreCase) &&
                    !url.StartsWith("/uploads", StringComparison.OrdinalIgnoreCase))
                    return m.Value;                       // leave normal site links alone
                return $"{attr}=\"{ToAbsoluteUrl(url)}\"";
            });
        }

        private string? ToAbsoluteUrl(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (Uri.TryCreate(path, UriKind.Absolute, out var abs) &&
                (abs.Scheme == Uri.UriSchemeHttp || abs.Scheme == Uri.UriSchemeHttps))
                return path;
            if (_http.BaseAddress == null) return path;
            return new Uri(_http.BaseAddress, path.TrimStart('~').TrimStart('/')).ToString();
        }
    }
}