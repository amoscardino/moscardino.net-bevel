namespace MoscardinoNetBevel.Data.Processors;

public sealed class TitleSlugProcessor : IProcessor<string, string>
{
    public string Process(string title) => BevelSlug.Slugify(title);
}
