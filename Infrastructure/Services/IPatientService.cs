using Clinic.Contracts.Patients;

namespace Clinic.Infrastructure.Services;

public interface IPatientService
{
    Task<PagedPatientsResponse> GetPatientsAsync(Guid clinicId, int pageNumber, int pageSize,
        string? search, CancellationToken cancellationToken);
    Task<CreatedPatientResponse> CreatePatientAsync(Guid clinicId, Guid userId,
        CreatePatientRequest request, CancellationToken cancellationToken);
    Task<PatientDetailsResponse?> GetPatientDetailsAsync(Guid clinicId, Guid patientId,
        CancellationToken cancellationToken);
    Task<PatientDocumentResponse?> UploadDocumentAsync(Guid clinicId, Guid patientId, Guid userId,
        UploadPatientDocumentRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<PatientDocumentResponse>?> GetDocumentsAsync(Guid clinicId, Guid patientId,
        int pageNumber, int pageSize, CancellationToken cancellationToken);
}
