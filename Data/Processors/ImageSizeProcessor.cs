using Meziantou.Framework.Imaging;
using Meziantou.Framework.Imaging.Metadata;

namespace MoscardinoNetBevel.Data.Processors;

public sealed record ImageSize(int Width, int Height);

// Reads the displayed size of a post's front-matter image, for the width/height attributes that let the browser reserve
// its space before it loads. Only the file header is read. Remote images have no known size.
public sealed class ImageSizeProcessor(IServiceProvider services) : IProcessor<string?, ImageSize?>
{
    private readonly string webRoot = PostImage.WebRoot(services);

    public ImageSize? Process(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || PostImage.IsRemote(imageUrl))
            return null;

        var info = Image.Identify(PostImage.LocalPath(webRoot, imageUrl));

        // EXIF orientations 5-8 turn the stored pixels a quarter turn for display, swapping width and height.
        var quarterTurn = info.Metadata?.Orientation is ExifOrientation.LeftTop
                                                        or ExifOrientation.RightTop
                                                        or ExifOrientation.RightBottom
                                                        or ExifOrientation.LeftBottom;

        return quarterTurn
            ? new ImageSize(info.Height, info.Width)
            : new ImageSize(info.Width, info.Height);
    }
}
