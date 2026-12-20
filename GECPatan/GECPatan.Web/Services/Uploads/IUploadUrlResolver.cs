namespace GECPatan.Web.Services.Uploads
{
    /// <summary>
    /// Single place that turns a path returned by the API into a URL the browser can load.
    /// </summary>
    public interface IUploadUrlResolver
    {
        /// <summary>
        /// "/uploads/x.jpg" -> "{Admin:BaseUrl}/uploads/x.jpg"
        /// other relative path -> "{Api:BaseUrl}/path"
        /// absolute http(s) / protocol-relative (e.g. blob storage) -> unchanged
        /// null/blank -> string.Empty
        /// </summary>
        string Resolve(string? path);

        /// <summary>Same as Resolve but returns null for null/blank (for nullable DTO properties).</summary>
        string? ResolveOrNull(string? path);

        /// <summary>
        /// Rewrites src="/uploads/..." and href="/uploads/..." inside rich-text HTML
        /// coming from the editor. Normal site links (href="/about") are left alone.
        /// </summary>
        string? ResolveHtml(string? html);
    }
}
