namespace MoscardinoNetBevel;

// Everything under /yyyy: posts and archive pages. Path is the one route token.
public interface IDatedRoute
{
    string Path { get; }
}
