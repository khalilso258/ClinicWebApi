namespace Clinic.Infrastructure.Services;

public sealed class LocalPatientDocumentStorage(IWebHostEnvironment environment, IConfiguration configuration)
    : IPatientDocumentStorage
{
    private readonly string _root = Path.GetFullPath(Path.IsPathRooted(configuration["PatientDocuments:StoragePath"]
        ?? string.Empty)
        ? configuration["PatientDocuments:StoragePath"]!
        : Path.Combine(environment.ContentRootPath, configuration["PatientDocuments:StoragePath"]
            ?? Path.Combine("App_Data", "PatientDocuments")));

    public async Task<string> SaveAsync(Guid clinicId, Guid patientId, string extension, Stream content,
        CancellationToken cancellationToken)
    {
        var storageKey = $"{clinicId:N}/{patientId:N}/{Guid.NewGuid():N}{extension}";
        var path = Resolve(storageKey);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        await content.CopyToAsync(output, cancellationToken);
        return storageKey;
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var path = Resolve(storageKey);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }

    private string Resolve(string storageKey)
    {
        var path = Path.GetFullPath(Path.Combine(_root, storageKey.Replace('/', Path.DirectorySeparatorChar)));
        if (!path.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("Invalid document storage key.");
        return path;
    }
}
