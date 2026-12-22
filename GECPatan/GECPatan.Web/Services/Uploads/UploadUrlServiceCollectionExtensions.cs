namespace GECPatan.Web.Services.Uploads
{
    public static class UploadUrlServiceCollectionExtensions
    {
        public static IServiceCollection AddUploadUrlResolver(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<UploadUrlOptions>(configuration.GetSection(UploadUrlOptions.SectionName));
            services.AddSingleton<IUploadUrlResolver, UploadUrlResolver>();
            return services;
        }
    }
}
