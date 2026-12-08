using Bevel.Markdown;

namespace MoscardinoNetBevel.Data;

// Shared service registration so build-time processors (DataStartup) and render-time components (Program.cs) use the
// same Markdown pipeline.
public static class SiteServices
{
    public static IServiceCollection AddSiteMarkdown(this IServiceCollection services)
        => services.AddBevelMarkdown();
}

public sealed class DataStartup : IBevelDataStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        => services.AddSiteMarkdown();
}
