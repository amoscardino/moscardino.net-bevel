using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using MoscardinoNetBevel.Data.Processors;

namespace MoscardinoNetBevel.Data;

// Adds the attributes the old Hexo site put on post HTML: images load lazily (lazy-images.js), and external links open
// in a new tab with rel="external nofollow noreferrer noopener" (external_link and hexo-filter-nofollow). It works on
// the syntax tree, so raw HTML in a post is left as written.
public sealed class PostHtmlExtension : IMarkdownExtension
{
    private const string ExternalRel = "external nofollow noreferrer noopener";

    public void Setup(MarkdownPipelineBuilder pipeline)
    {
        pipeline.DocumentProcessed -= OnDocumentProcessed;
        pipeline.DocumentProcessed += OnDocumentProcessed;
    }

    public void Setup(MarkdownPipeline pipeline, IMarkdownRenderer renderer)
    {
    }

    private static void OnDocumentProcessed(MarkdownDocument document)
    {
        foreach (var inline in document.Descendants<Inline>())
        {
            switch (inline)
            {
                case LinkInline { IsImage: true } image:
                    image.GetAttributes().AddPropertyIfNotExist("loading", "lazy");
                    break;

                case LinkInline link when ExternalLinkProcessor.IsExternal(link.Url):
                case AutolinkInline { IsEmail: false } autolink when ExternalLinkProcessor.IsExternal(autolink.Url):
                    var attributes = inline.GetAttributes();
                    attributes.AddPropertyIfNotExist("target", "_blank");
                    attributes.AddPropertyIfNotExist("rel", ExternalRel);
                    break;
            }
        }
    }
}
