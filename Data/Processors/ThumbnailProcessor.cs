using Meziantou.Framework.Imaging;
using Meziantou.Framework.Imaging.Formats;

namespace MoscardinoNetBevel.Data.Processors;

// Turns a post's front-matter image ("/images/foo.jpg" or "images/foo.jpg") into a small inline thumbnail: the file
// under wwwroot is cropped to fill 150x50, encoded as lossy WebP and returned as a base64 data URL. Absolute (remote)
// URLs pass through unchanged.
public sealed class ThumbnailProcessor : IProcessor<string?, string?>
{
    private const int Width = 150;
    private const int Height = 50;

    private static readonly WebPEncoder Encoder = new()
    {
        Compression = WebPCompression.Lossy,
        Quality = 20,
        MetadataHandling = MetadataHandling.Strip,
    };

    private readonly string webRoot;

    public ThumbnailProcessor(IServiceProvider services)
    {
        var contentRoot = services.GetService<IHostEnvironment>()?.ContentRootPath ?? Directory.GetCurrentDirectory();
        webRoot = Path.Combine(contentRoot, "wwwroot");
    }

    public string? Process(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return null;

        if (imageUrl.StartsWith("//") || Uri.IsWellFormedUriString(imageUrl, UriKind.Absolute))
            return imageUrl;

        var relativePath = Uri.UnescapeDataString(imageUrl.TrimStart('/').Split('?', '#')[0]);
        var path = Path.GetFullPath(Path.Combine(webRoot, relativePath));
        if (!File.Exists(path))
            throw new FileNotFoundException($"Post image '{imageUrl}' was not found under wwwroot.", path);

        using var image = Image.Load(path);
        image.AutoOrient();
        image.Resize(new ResizeOptions(Width, Height) { Mode = ResizeMode.Cover });

        using var stream = new MemoryStream();
        image.Frames[0].Save(stream, Encoder);

        return "data:image/webp;base64," + Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length);
    }
}