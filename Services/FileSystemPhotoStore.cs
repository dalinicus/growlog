using Microsoft.Extensions.Options;

namespace grow_log.Services;

public class PhotoStorageOptions
{
    // Relative paths resolve against the content root; mount the PVC here in k8s.
    public string Path { get; set; } = "data/photos";
}

public sealed class FileSystemPhotoStore : IPhotoStore
{
    private readonly string _root;

    public FileSystemPhotoStore(IOptions<PhotoStorageOptions> options, IWebHostEnvironment env)
    {
        _root = System.IO.Path.GetFullPath(options.Value.Path, env.ContentRootPath);
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(int growId, Stream content, string extension, CancellationToken ct = default)
    {
        var ext = extension.ToLowerInvariant();
        if (ext.Length is < 2 or > 6 || ext[0] != '.' || !ext.Skip(1).All(char.IsAsciiLetterOrDigit))
        {
            throw new ArgumentException("Invalid file extension.", nameof(extension));
        }

        var key = $"{growId}/{Guid.NewGuid():N}{ext}";
        var path = ResolvePath(key)!;
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);

        await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(file, ct);
        return key;
    }

    public Task<Stream?> OpenReadAsync(string key, CancellationToken ct = default)
    {
        var path = ResolvePath(key);
        Stream? stream = path is not null && File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true)
            : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string key, CancellationToken ct = default)
    {
        var path = ResolvePath(key);
        if (path is not null)
        {
            File.Delete(path);
        }
        return Task.CompletedTask;
    }

    // Null when the key would escape the root.
    private string? ResolvePath(string key)
    {
        var path = System.IO.Path.GetFullPath(key, _root);
        return path.StartsWith(_root + System.IO.Path.DirectorySeparatorChar, StringComparison.Ordinal) ? path : null;
    }
}
