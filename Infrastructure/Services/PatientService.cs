using Clinic.Contracts.Patients;
using Clinic.Models.Clinic;
using Clinic.Models.Physiotherapy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Clinic.Infrastructure.Services;

public sealed class PatientService(
    ClinicDbContext dbContext,
    IPatientDocumentStorage documentStorage,
    IOptions<PatientDocumentOptions> documentOptions
) : IPatientService
{
    public async Task<PagedPatientsResponse> GetPatientsAsync(
        Guid clinicId,
        int pageNumber,
        int pageSize,
        string? search,
        CancellationToken cancellationToken
    )
    {
        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber));
        if (pageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var query = dbContext
            .Set<Patient>()
            .AsNoTracking()
            .Where(patient => patient.ClinicId == clinicId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(patient =>
                (patient.FirstName + " " + patient.LastName).Contains(term)
                || patient.FirstName.Contains(term)
                || patient.LastName.Contains(term)
                || (patient.PhoneNumber != null && patient.PhoneNumber.Contains(term))
                || patient.MedicalRecordNumber.Contains(term)
            );
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var patients = await query
            .OrderBy(patient => patient.LastName)
            .ThenBy(patient => patient.FirstName)
            .ThenBy(patient => patient.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(patient => new PatientListItemResponse(
                patient.Id,
                patient.MedicalRecordNumber,
                patient.FirstName + " " + patient.LastName,
                patient.PhoneNumber,
                patient.Email,
                patient.CreatedAtUtc,
                patient.IsActive ? "Active" : "Inactive"
            ))
            .ToListAsync(cancellationToken);

        return new PagedPatientsResponse(totalCount, pageNumber, pageSize, patients);
    }

    public async Task<CreatedPatientResponse> CreatePatientAsync(
        Guid clinicId,
        Guid userId,
        CreatePatientRequest request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable,
            cancellationToken
        );
        var counter = await dbContext.ClinicPatientNumberCounters.SingleOrDefaultAsync(
            item => item.ClinicId == clinicId,
            cancellationToken
        );
        if (counter is null)
        {
            counter = new ClinicPatientNumberCounter { ClinicId = clinicId, NextNumber = 2 };
            dbContext.ClinicPatientNumberCounters.Add(counter);
        }
        else
        {
            counter.NextNumber++;
        }
        var recordNumber = counter.NextNumber - 1;

        var info = request.PersonalInformation;
        var now = DateTime.UtcNow;
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            ClinicId = clinicId,
            MedicalRecordNumber = $"{recordNumber:D8}",
            FirstName = info.FirstName.Trim(),
            LastName = info.LastName.Trim(),
            DateOfBirth = info.DateOfBirth,
            Gender = info.Gender,
            PhoneNumber = TrimOrNull(info.PhoneNumber),
            Email = TrimOrNull(info.Email),
            NationalId = TrimOrNull(info.NationalId),
            BloodType = info.BloodType,
            Notes = TrimOrNull(info.Notes),
            IsActive = true,
            CreatedAtUtc = now,
            CreatedByUserId = userId,
        };

        var address = request.Address;
        var contact = request.EmergencyContact;
        if (HasAddress(address) || HasContact(contact))
        {
            patient.Address = new PatientAddress
            {
                Id = Guid.NewGuid(),
                ClinicId = clinicId,
                Country = TrimOrNull(address?.Country),
                City = TrimOrNull(address?.City),
                District = TrimOrNull(address?.District),
                Street = TrimOrNull(address?.Street),
                Details = TrimOrNull(address?.Details),
                EmergencyContactName = TrimOrNull(contact?.Name),
                EmergencyContactRelationship = TrimOrNull(contact?.Relationship),
                EmergencyContactPhone = TrimOrNull(contact?.PhoneNumber),
                EmergencyContactAlternatePhone = TrimOrNull(contact?.AlternatePhoneNumber),
            };
        }

        if (request.MedicalConditions is { Count: > 0 })
            dbContext.PatientMedicalConditions.AddRange(
                request.MedicalConditions.Select(item => new PatientMedicalCondition
                {
                    Id = Guid.NewGuid(),
                    ClinicId = clinicId,
                    PatientId = patient.Id,
                    ConditionName = item.ConditionName.Trim(),
                    DiagnosedAt = item.DiagnosedAt,
                    Status = item.Status!.Value,
                    Notes = TrimOrNull(item.Notes),
                    CreatedAtUtc = now,
                })
            );

        if (request.Surgeries is { Count: > 0 })
            dbContext.PatientSurgeries.AddRange(
                request.Surgeries.Select(item => new PatientSurgery
                {
                    Id = Guid.NewGuid(),
                    ClinicId = clinicId,
                    PatientId = patient.Id,
                    SurgeryName = item.SurgeryName.Trim(),
                    SurgeryDate = item.SurgeryDate,
                    Hospital = TrimOrNull(item.Hospital),
                    Notes = TrimOrNull(item.Notes),
                    CreatedAtUtc = now,
                })
            );

        if (request.FamilyHistory is { Count: > 0 })
            dbContext.PatientFamilyHistories.AddRange(
                request.FamilyHistory.Select(item => new PatientFamilyHistory
                {
                    Id = Guid.NewGuid(),
                    ClinicId = clinicId,
                    PatientId = patient.Id,
                    Relationship = item.Relationship!.Value.ToString(),
                    ConditionName = item.ConditionName.Trim(),
                    IsCancer = item.IsCancer,
                    CancerType = TrimOrNull(item.CancerType),
                    Notes = TrimOrNull(item.Notes),
                    CreatedAtUtc = now,
                })
            );

        if (request.Medications is { Count: > 0 })
            dbContext.PatientMedications.AddRange(
                request.Medications.Select(item => new PatientMedication
                {
                    Id = Guid.NewGuid(),
                    ClinicId = clinicId,
                    PatientId = patient.Id,
                    MedicationName = item.MedicationName.Trim(),
                    Purpose = item.Purpose.Trim(),
                    Dosage = TrimOrNull(item.Dosage),
                    Frequency = TrimOrNull(item.Frequency),
                    StartDate = item.StartDate,
                    EndDate = item.EndDate,
                    Status = item.Status!.Value,
                    Notes = TrimOrNull(item.Notes),
                    CreatedAtUtc = now,
                })
            );

        dbContext.Set<Patient>().Add(patient);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new CreatedPatientResponse(
            patient.Id,
            patient.MedicalRecordNumber,
            patient.FirstName,
            patient.LastName,
            patient.DateOfBirth,
            patient.Gender?.ToString(),
            patient.PhoneNumber,
            patient.Email,
            patient.NationalId,
            patient.BloodType?.ToString(),
            patient.Notes,
            patient.Address is null
                ? null
                : new CreatedPatientAddressResponse(
                    patient.Address.Country,
                    patient.Address.City,
                    patient.Address.District,
                    patient.Address.Street,
                    patient.Address.Details
                ),
            patient.Address is null
                ? null
                : new CreatedEmergencyContactResponse(
                    patient.Address.EmergencyContactName,
                    patient.Address.EmergencyContactRelationship,
                    patient.Address.EmergencyContactPhone,
                    patient.Address.EmergencyContactAlternatePhone
                ),
            patient.CreatedAtUtc,
            patient.IsActive
        );
    }

    public async Task<PatientDetailsResponse?> GetPatientDetailsAsync(
        Guid clinicId,
        Guid patientId,
        CancellationToken cancellationToken
    )
    {
        var patient = await dbContext
            .Set<Patient>()
            .AsNoTracking()
            .Where(p => p.ClinicId == clinicId && p.Id == patientId)
            .Select(p => new PatientDetailsResponse(
                p.Id,
                p.FirstName,
                p.LastName,
                p.MedicalRecordNumber,
                p.DateOfBirth,
                p.Gender.HasValue ? p.Gender.Value.ToString() : null,
                p.PhoneNumber,
                p.Email,
                p.NationalId,
                p.BloodType.HasValue ? p.BloodType.Value.ToString() : null,
                p.Notes,
                p.IsActive,
                p.CreatedAtUtc,
                p.Address == null
                    ? null
                    : new PatientDetailsAddressResponse(
                        p.Address.Country,
                        p.Address.City,
                        p.Address.District,
                        p.Address.Street,
                        p.Address.Details,
                        new PatientDetailsEmergencyContactResponse(
                            p.Address.EmergencyContactName,
                            p.Address.EmergencyContactRelationship,
                            p.Address.EmergencyContactPhone,
                            p.Address.EmergencyContactAlternatePhone
                        )
                    ),
                Array.Empty<PatientMedicalConditionResponse>(),
                Array.Empty<PatientSurgeryResponse>(),
                Array.Empty<PatientFamilyHistoryResponse>(),
                Array.Empty<PatientMedicationResponse>()
            ))
            .SingleOrDefaultAsync(cancellationToken);
        if (patient is null)
            return null;

        var chronicConditions = await dbContext
            .PatientMedicalConditions.AsNoTracking()
            .Where(c => c.ClinicId == clinicId && c.PatientId == patientId)
            .OrderByDescending(c => c.CreatedAtUtc)
            .ThenBy(c => c.Id)
            .Select(c => new PatientMedicalConditionResponse(
                c.Id,
                c.ConditionName,
                c.DiagnosedAt,
                c.Status.ToString(),
                c.Notes
            ))
            .ToListAsync(cancellationToken);

        var surgeries = await dbContext
            .PatientSurgeries.AsNoTracking()
            .Where(s => s.ClinicId == clinicId && s.PatientId == patientId)
            .OrderByDescending(s => s.CreatedAtUtc)
            .ThenBy(s => s.Id)
            .Select(s => new PatientSurgeryResponse(
                s.Id,
                s.SurgeryName,
                s.SurgeryDate,
                s.Hospital,
                s.Notes
            ))
            .ToListAsync(cancellationToken);

        var familyHistory = await dbContext
            .PatientFamilyHistories.AsNoTracking()
            .Where(f => f.ClinicId == clinicId && f.PatientId == patientId)
            .OrderByDescending(f => f.CreatedAtUtc)
            .ThenBy(f => f.Id)
            .Select(f => new PatientFamilyHistoryResponse(
                f.Id,
                f.Relationship,
                f.ConditionName,
                f.IsCancer,
                f.CancerType,
                f.Notes
            ))
            .ToListAsync(cancellationToken);

        var medications = await dbContext
            .PatientMedications.AsNoTracking()
            .Where(m => m.ClinicId == clinicId && m.PatientId == patientId)
            .OrderByDescending(m => m.CreatedAtUtc)
            .ThenBy(m => m.Id)
            .Select(m => new PatientMedicationResponse(
                m.Id,
                m.MedicationName,
                m.Purpose,
                m.Dosage,
                m.Frequency,
                m.StartDate,
                m.EndDate,
                m.Status.ToString(),
                m.Notes
            ))
            .ToListAsync(cancellationToken);

        return patient with
        {
            ChronicConditions = chronicConditions,
            Surgeries = surgeries,
            FamilyMedicalHistory = familyHistory,
            Medications = medications,
        };
    }

    public async Task<PatientDocumentResponse?> UploadDocumentAsync(
        Guid clinicId,
        Guid patientId,
        Guid userId,
        UploadPatientDocumentRequest request,
        CancellationToken cancellationToken
    )
    {
        var patientExists = await dbContext
            .Set<Patient>()
            .AsNoTracking()
            .AnyAsync(
                patient => patient.ClinicId == clinicId && patient.Id == patientId,
                cancellationToken
            );
        if (!patientExists)
            return null;

        var file = request.File;
        if (!Enum.IsDefined(request.DocumentType))
            throw new PatientDocumentValidationException("DocumentType is invalid.");
        if (file is null || file.Length == 0)
            throw new PatientDocumentValidationException("A non-empty file is required.");
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowed = documentOptions.Value.AllowedExtensions;
        if (!allowed.TryGetValue(extension, out var allowedContentTypes))
            throw new PatientDocumentValidationException("The file extension is not allowed.");
        if (file.Length > documentOptions.Value.MaximumFileSizeBytes)
            throw new PatientDocumentValidationException(
                "The file exceeds the maximum allowed size."
            );
        var contentType = file.ContentType?.Split(';')[0].Trim().ToLowerInvariant();
        if (
            contentType is null
            || !allowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase)
        )
            throw new PatientDocumentValidationException(
                "The file content type does not match an allowed type."
            );
        await using (var probe = file.OpenReadStream())
        {
            if (!await HasValidSignatureAsync(extension, probe, cancellationToken))
                throw new PatientDocumentValidationException(
                    "The file content does not match its extension."
                );
        }

        string? storageKey = null;
        try
        {
            var uploader = await dbContext
                .Users.AsNoTracking()
                .Where(user => user.Id == userId)
                .Select(user => user.DisplayName ?? (user.FirstName + " " + user.LastName))
                .SingleOrDefaultAsync(cancellationToken);
            await using (var stream = file.OpenReadStream())
                storageKey = await documentStorage.SaveAsync(
                    clinicId,
                    patientId,
                    extension,
                    stream,
                    cancellationToken
                );

            var document = new PatientDocument
            {
                Id = Guid.NewGuid(),
                ClinicId = clinicId,
                PatientId = patientId,
                DocumentType = request.DocumentType,
                FileName = Path.GetFileName(file.FileName),
                FileUrl = storageKey,
                ContentType = contentType,
                FileSize = file.Length,
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                UploadedAtUtc = DateTime.UtcNow,
                UploadedByUserId = userId,
            };
            dbContext.Set<PatientDocument>().Add(document);
            await dbContext.SaveChangesAsync(cancellationToken);
            return new PatientDocumentResponse(
                document.Id,
                document.FileName,
                document.DocumentType.ToString(),
                document.Description,
                uploader,
                document.UploadedAtUtc,
                document.FileSize
            );
        }
        catch
        {
            if (storageKey is not null)
                await documentStorage.DeleteAsync(storageKey, CancellationToken.None);
            throw;
        }
    }

    public async Task<IReadOnlyList<PatientDocumentResponse>?> GetDocumentsAsync(
        Guid clinicId,
        Guid patientId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        var exists = await dbContext
            .Set<Patient>()
            .AsNoTracking()
            .AnyAsync(
                patient => patient.ClinicId == clinicId && patient.Id == patientId,
                cancellationToken
            );
        if (!exists)
            return null;
        return await dbContext
            .Set<PatientDocument>()
            .AsNoTracking()
            .Where(document => document.ClinicId == clinicId && document.PatientId == patientId)
            .OrderByDescending(document => document.UploadedAtUtc)
            .ThenBy(document => document.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(document => new PatientDocumentResponse(
                document.Id,
                document.FileName,
                document.DocumentType.ToString(),
                document.Description,
                dbContext
                    .Users.Where(user => user.Id == document.UploadedByUserId)
                    .Select(user => user.DisplayName ?? (user.FirstName + " " + user.LastName))
                    .SingleOrDefault(),
                document.UploadedAtUtc,
                document.FileSize
            ))
            .ToListAsync(cancellationToken);
    }

    private static async Task<bool> HasValidSignatureAsync(
        string extension,
        Stream stream,
        CancellationToken cancellationToken
    )
    {
        var bytes = new byte[8];
        var read = await stream.ReadAsync(bytes.AsMemory(), cancellationToken);
        return extension switch
        {
            ".pdf" => read >= 5 && bytes.AsSpan(0, 5).SequenceEqual("%PDF-"u8),
            ".png" => read >= 8
                && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            ".jpg" or ".jpeg" => read >= 3
                && bytes[0] == 0xff
                && bytes[1] == 0xd8
                && bytes[2] == 0xff,
            ".gif" => read >= 6
                && (
                    bytes.AsSpan(0, 6).SequenceEqual("GIF87a"u8)
                    || bytes.AsSpan(0, 6).SequenceEqual("GIF89a"u8)
                ),
            ".txt" => read > 0 && !bytes.AsSpan(0, read).Contains((byte)0),
            _ => false,
        };
    }

    private static bool HasAddress(PatientAddressRequest? address) =>
        address is not null
        && (
            HasValue(address.Country)
            || HasValue(address.City)
            || HasValue(address.District)
            || HasValue(address.Street)
            || HasValue(address.Details)
        );

    private static bool HasContact(EmergencyContactRequest? contact) =>
        contact is not null
        && (
            HasValue(contact.Name)
            || HasValue(contact.Relationship)
            || HasValue(contact.PhoneNumber)
            || HasValue(contact.AlternatePhoneNumber)
        );

    private static bool HasValue(string? value) => !string.IsNullOrWhiteSpace(value);

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed class PatientDocumentOptions
{
    public long MaximumFileSizeBytes { get; set; } = 10 * 1024 * 1024;
    public Dictionary<string, string[]> AllowedExtensions { get; set; } =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = ["application/pdf"],
            [".png"] = ["image/png"],
            [".jpg"] = ["image/jpeg"],
            [".jpeg"] = ["image/jpeg"],
            [".gif"] = ["image/gif"],
            [".txt"] = ["text/plain"],
        };
}

public sealed class PatientDocumentValidationException(string message) : Exception(message);
