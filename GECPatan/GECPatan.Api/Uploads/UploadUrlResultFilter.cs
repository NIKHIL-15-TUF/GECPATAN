using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace GECPatan.Api.Uploads
{
    /// <summary>
    /// Global result filter: every successful JSON response leaves the API with absolute
    /// upload URLs, so GECPatan.Web (or any other client) can use the paths as they are.
    /// Controllers keep returning the stored "/uploads/..." values.
    /// </summary>
    public sealed class UploadUrlResultFilter : IAsyncResultFilter
    {
        private readonly UploadUrlRewriter _rewriter;
        private readonly UploadUrlOptions _options;
        private readonly JsonSerializerOptions _json;

        public UploadUrlResultFilter(
            UploadUrlRewriter rewriter,
            IOptions<UploadUrlOptions> options,
            IOptions<Microsoft.AspNetCore.Mvc.JsonOptions> jsonOptions)
        {
            _rewriter = rewriter;
            _options = options.Value;
            _json = jsonOptions.Value.JsonSerializerOptions;
        }

        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            if (context.Result is ObjectResult { Value: not null } result &&
                (result.StatusCode ?? StatusCodes.Status200OK) is >= 200 and < 300 &&
                result.Value is not ProblemDetails)
            {
                var node = JsonSerializer.SerializeToNode(result.Value, result.Value.GetType(), _json);
                result.Value = _rewriter.Rewrite(node, GetBaseUrl(context.HttpContext.Request));
                result.DeclaredType = null;   // value is now a JsonNode; don't serialize as the old DTO type
            }

            await next();
        }

        private string GetBaseUrl(HttpRequest request)
        {
            var configured = _options.PublicBaseUrl?.Trim();
            return !string.IsNullOrEmpty(configured)
                ? configured.TrimEnd('/')
                : $"{request.Scheme}://{request.Host}{request.PathBase}";
        }
    }
}
