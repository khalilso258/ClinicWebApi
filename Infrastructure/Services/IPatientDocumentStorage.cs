namespace Clinic.Infrastructure.Services;

public interface IPatientDocumentStorage
{
    Task<string> SaveAsync(Guid clinicId, Guid patientId, string extension, Stream content,
        CancellationToken cancellationToken);
    Task DeleteAsync(string storageKey, CancellationToken cancellationToken);
}
