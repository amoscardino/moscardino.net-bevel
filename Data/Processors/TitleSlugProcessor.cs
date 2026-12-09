using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MoscardinoNetBevel.Data.Processors;

// Slugs posts the way the old Hexo site did (hexo-util's slugize with lowercasing, as Hexo's :post_title permalink
// token used it), so existing post URLs stay the same. Unlike BevelSlug.Slugify, only ASCII punctuation and whitespace
// become separators: "Synology DS918+" is "synology-ds918" and "The CSS Files – Variables" keeps its en dash.
public sealed class TitleSlugProcessor : IProcessor<string, string>
{
    public string Process(string title) => Slugify(title, lowercase: true);

    public string Slugify(string title, bool lowercase)
    {
        var slug = StripDiacritics(title);
        slug = ControlChars.Replace(slug, "");
        slug = SpecialChars.Replace(slug, "-");
        slug = RepeatedSeparators.Replace(slug, "-");
        slug = slug.Trim('-');
        return lowercase ? slug.ToLowerInvariant() : slug;
    }

    private static string StripDiacritics(string value)
    {
        var builder = new StringBuilder(value.Length);

        foreach (var c in value.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                builder.Append(c);
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    // Plain Regex fields: [GeneratedRegex] isn't available when Bevel's prebuild step compiles processors.
    private static readonly Regex ControlChars = new(@"[\u0000-\u001f]", RegexOptions.Compiled);
    private static readonly Regex SpecialChars = new(@"[\s~`!@#$%^&*()\-_+=\[\]{}|\\;:""'<>,.?/]+", RegexOptions.Compiled);
    private static readonly Regex RepeatedSeparators = new("-{2,}", RegexOptions.Compiled);
}
