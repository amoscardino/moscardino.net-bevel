namespace MoscardinoNetBevel.Data.Processors;

// Finds a post's front-matter image ("/images/foo.jpg" or "images/foo.jpg") under wwwroot, for the processors that read
// the file.
internal static class PostImage
{
    public static string WebRoot(IServiceProvider services)
        => Path.Combine(services.GetService<IHostEnvironment>()?.ContentRootPath ?? Directory.GetCurrentDirectory(), "wwwroot");

    // Absolute and protocol-relative URLs point at another site, so there is no file to read.
    public static bool IsRemote(string imageUrl)
        => imageUrl.StartsWith("//") || Uri.IsWellFormedUriString(imageUrl, UriKind.Absolute);

    // Throws when the file is missing, so a typo in front matter fails the build.
    public static string LocalPath(string webRoot, string imageUrl)
    {
        var relativePath = Uri.UnescapeDataString(imageUrl.TrimStart('/').Split('?', '#')[0]);
        var path = Path.GetFullPath(Path.Combine(webRoot, relativePath));

        return File.Exists(path)
            ? path
            : throw new FileNotFoundException($"Post image '{imageUrl}' was not found under wwwroot.", path);
    }
}
