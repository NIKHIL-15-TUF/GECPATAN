using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;

namespace GECPatan.Web.Services.Uploads
{
    public class UploadUrlResolver : IUploadUrlResolver
    {
        // src|href="/something" (single leading slash only, so "//cdn..." is skipped)
        private static readonly Regex HtmlUrlRx = new(
            "(?<attr>src|href)=\"(?<url>/(?!/)[^\"]*)\"",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private readonly Uri? _adminBase;
        private readonly Uri? _apiBase;
        private readonly string _uploadPrefix;

        public UploadUrlResolver(
            IOptions<UploadUrlOptions> options,
            IConfiguration configuration,
            ILogger<UploadUrlResolver> logger)
        {
            var o = options.Value;

            _uploadPrefix = "/" + (o.UploadPathPrefix ?? "/uploads").Trim().Trim('/');
            _adminBase = ToBase(o.BaseUrl);
            _apiBase = ToBase(configuration["Api:BaseUrl"]);

            if (_adminBase is null)
            {
                logger.LogWarning(
                    "Admin:BaseUrl is not configured - '{Prefix}' files will be resolved against Api:BaseUrl instead.",
                    _uploadPrefix);
            }
        }

        public string Resolve(string? path) => ResolveOrNull(path) ?? string.Empty;

        public string? ResolveOrNull(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;

            var p = path.Trim().Replace('\\', '/');

            // Already absolute (blob storage / CDN / external) or protocol-relative.
            if (p.StartsWith("//", StringComparison.Ordinal)) return p;
            if (Uri.TryCreate(p, UriKind.Absolute, out var abs) &&
                (abs.Scheme == Uri.UriSchemeHttp || abs.Scheme == Uri.UriSchemeHttps))
                return p;

            // Normalise "~/uploads/x", "uploads/x", "/uploads/x" -> "/uploads/x"
            p = "/" + p.TrimStart('~').TrimStart('/');

            var isUpload = p.Equals(_uploadPrefix, StringComparison.OrdinalIgnoreCase) ||
                           p.StartsWith(_uploadPrefix + "/", StringComparison.OrdinalIgnoreCase);

            var host = isUpload ? (_adminBase ?? _apiBase) : _apiBase;
            if (host is null) return p;               // nothing configured: leave site-relative

            return new Uri(host, p.TrimStart('/')).AbsoluteUri;   // also percent-encodes spaces
        }

        public string? ResolveHtml(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return html;

            return HtmlUrlRx.Replace(html, m =>
            {
                var attr = m.Groups["attr"].Value;
                var url = m.Groups["url"].Value;

                var isUpload = url.StartsWith(_uploadPrefix + "/", StringComparison.OrdinalIgnoreCase);
                var isSrc = attr.Equals("src", StringComparison.OrdinalIgnoreCase);
                if (!isUpload && !isSrc) return m.Value;   // normal site link: leave alone
                // uploads -> Admin host; any other site-relative image -> Api host (previous behaviour)

                return $"{attr}=\"{Resolve(url)}\"";
            });
        }

        private static Uri? ToBase(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            // trailing slash so a base with a virtual directory (https://host/admin/) keeps it
            return Uri.TryCreate(url.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var u) ? u : null;
        }
    }
}
