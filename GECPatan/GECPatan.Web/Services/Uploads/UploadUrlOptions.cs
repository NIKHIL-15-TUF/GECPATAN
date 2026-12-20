namespace GECPatan.Web.Services.Uploads
{
    /// <summary>
    /// Bound from the "Admin" section of GECPatan.Web appsettings.
    /// </summary>
    public class UploadUrlOptions
    {
        public const string SectionName = "Admin";

        /// <summary>
        /// Public base URL of GECPatan.Admin (where wwwroot/uploads is served from),
        /// e.g. "https://admin.gecpatan.ac.in". Config key: Admin:BaseUrl.
        /// </summary>
        public string? BaseUrl { get; set; }

        /// <summary>
        /// Paths starting with this prefix are served by Admin. Default "/uploads"
        /// (matches FileStorageService, which saves to wwwroot/uploads/{folder}).
        /// </summary>
        public string UploadPathPrefix { get; set; } = "/uploads";
    }
}
