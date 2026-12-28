namespace GECPatan.Api.Uploads
{
    /// <summary>
    /// Bound from the "Uploads" section of GECPatan.Api appsettings.
    /// </summary>
    public class UploadUrlOptions
    {
        public const string SectionName = "Uploads";

        /// <summary>
        /// Public base URL that serves the uploaded files, e.g. "https://admin.gecpatan.ac.in"
        /// (the host that serves Admin's wwwroot/uploads). Leave empty to use the API's own
        /// address (works when the API itself serves /uploads, as it does today).
        /// </summary>
        public string? PublicBaseUrl { get; set; }

        /// <summary>Paths starting with this prefix are treated as uploaded files.</summary>
        public string PathPrefix { get; set; } = "/uploads";
    }
}
