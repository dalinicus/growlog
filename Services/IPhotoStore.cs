namespace grow_log.Services;

// Stores photo bytes; the returned key is what gets saved on the entry.
public interface IPhotoStore
{
    // extension includes the dot, e.g. ".jpg".
    Task<string> SaveAsync(int growId, Stream content, string extension, CancellationToken ct = default);

    Task<Stream?> OpenReadAsync(string key, CancellationToken ct = default);

    Task DeleteAsync(string key, CancellationToken ct = default);
}
