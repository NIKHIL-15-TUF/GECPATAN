using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace GECPatan.Api.Uploads
{
    /// <summary>
    /// Turns stored upload paths ("/uploads/x/y.jpg") into absolute URLs.
    /// Works on plain string values and on rich-text HTML (src/href attributes).
    /// </summary>
    public sealed class UploadUrlRewriter
    {
        private readonly string _prefix;   // "uploads" (no slashes)
        private readonly Regex _htmlRx;

        public UploadUrlRewriter(string? pathPrefix)
        {
            _prefix = (string.IsNullOrWhiteSpace(pathPrefix) ? "/uploads" : pathPrefix).Trim().Trim('/');

            // src="/uploads/..", href='/uploads/..', also poster= and data-src=
            _htmlRx = new Regex(
                @"(?<pre>\b(?:src|href|poster|data-src)\s*=\s*)(?<q>[""'])(?<path>~?/?" +
                Regex.Escape(_prefix) + @"/[^""']*)\k<q>",
                RegexOptions.IgnoreCase | RegexOptions.Compiled);
        }

        /// <summary>Rewrites one string value. Returns the input unchanged if it holds no upload path.</summary>
        public string? Rewrite(string? value, string baseUrl)
        {
            if (string.IsNullOrEmpty(value)) return value;

            // Whole value is a path: "/uploads/a/b.pdf", "uploads/a/b.pdf", "~/uploads/a/b.pdf"
            if (value.IndexOf('<') < 0 && TryNormalize(value, out var rel))
                return Combine(baseUrl, rel);

            // Rich-text HTML containing upload links
            if (value.IndexOf('<') >= 0 &&
                value.Contains(_prefix + "/", StringComparison.OrdinalIgnoreCase))
            {
                return _htmlRx.Replace(value, m =>
                {
                    TryNormalize(m.Groups["path"].Value, out var rel2);
                    var q = m.Groups["q"].Value;
                    return m.Groups["pre"].Value + q + Combine(baseUrl, rel2) + q;
                });
            }

            return value;
        }

        /// <summary>Rewrites every matching string inside a JSON tree (in place) and returns the tree.</summary>
        public JsonNode? Rewrite(JsonNode? node, string baseUrl)
        {
            switch (node)
            {
                case JsonObject obj:
                    foreach (var kv in obj.ToList())
                    {
                        if (kv.Value is JsonValue v && v.TryGetValue<string>(out var s))
                        {
                            var n = Rewrite(s, baseUrl);
                            if (!string.Equals(n, s, StringComparison.Ordinal)) obj[kv.Key] = JsonValue.Create(n);
                        }
                        else if (kv.Value is not null)
                        {
                            Rewrite(kv.Value, baseUrl);
                        }
                    }
                    return obj;

                case JsonArray arr:
                    for (var i = 0; i < arr.Count; i++)
                    {
                        if (arr[i] is JsonValue v && v.TryGetValue<string>(out var s))
                        {
                            var n = Rewrite(s, baseUrl);
                            if (!string.Equals(n, s, StringComparison.Ordinal)) arr[i] = JsonValue.Create(n);
                        }
                        else if (arr[i] is not null)
                        {
                            Rewrite(arr[i], baseUrl);
                        }
                    }
                    return arr;

                case JsonValue val when val.TryGetValue<string>(out var str):
                    return JsonValue.Create(Rewrite(str, baseUrl));

                default:
                    return node;
            }
        }

        // "~/uploads/a b.jpg" -> "uploads/a b.jpg" (only if it starts with the upload prefix)
        private bool TryNormalize(string value, out string rel)
        {
            rel = value.Trim().Replace('\\', '/').TrimStart('~').TrimStart('/');
            return rel.StartsWith(_prefix + "/", StringComparison.OrdinalIgnoreCase);
        }

        private static string Combine(string baseUrl, string rel)
        {
            // percent-encode each segment (spaces etc.) unless it is already encoded
            var segs = rel.Split('/').Select(s => s.Contains('%') ? s : Uri.EscapeDataString(s));
            return baseUrl.TrimEnd('/') + "/" + string.Join('/', segs);
        }
    }
}
