using System.Security.Claims;
using Clinic.Contracts.Patients;
using Clinic.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Controllers;

[ApiController]
[Authorize]
[Route("api/patients")]
public sealed class PatientsController(IPatientService patientService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedPatientsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedPatientsResponse>> GetPatients(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null, CancellationToken cancellationToken = default)
    {
        if (!TryGetClinicId(out var clinicId)) return Unauthorized(new { error = "The access token has no valid clinic." });
        if (pageNumber < 1 || pageSize is < 1 or > 100)
            return BadRequest(new { error = "pageNumber must be positive and pageSize must be between 1 and 100." });

        return Ok(await patientService.GetPatientsAsync(clinicId, pageNumber, pageSize, search, cancellationToken));
    }

    /// <summary>Returns patient details for the authenticated user's clinic.</summary>
    [HttpGet("{patientId:guid}")]
    [ProducesResponseType<PatientDetailsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PatientDetailsResponse>> GetPatientDetails(Guid patientId,
        CancellationToken cancellationToken)
    {
        if (!TryGetClinicId(out var clinicId)) return Unauthorized(new { error = "The access token has no valid clinic." });
        var response = await patientService.GetPatientDetailsAsync(clinicId, patientId, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    /// <summary>Uploads a private patient document.</summary>
    [HttpPost("{patientId:guid}/documents")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<PatientDocumentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PatientDocumentResponse>> UploadDocument(Guid patientId,
        [FromForm] UploadPatientDocumentRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetClinicId(out var clinicId)) return Unauthorized(new { error = "The access token has no valid clinic." });
        if (!TryGetUserId(out var userId)) return Unauthorized(new { error = "The access token has no valid user." });
        try
        {
            var response = await patientService.UploadDocumentAsync(clinicId, patientId, userId, request, cancellationToken);
            if (response is null) return NotFound();
            return Created($"/api/patients/{patientId}/documents/{response.Id}", response);
        }
        catch (PatientDocumentValidationException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    /// <summary>Lists documents for a patient in the authenticated user's clinic.</summary>
    [HttpGet("{patientId:guid}/documents")]
    [ProducesResponseType<IReadOnlyList<PatientDocumentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PatientDocumentResponse>>> GetDocuments(Guid patientId,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetClinicId(out var clinicId)) return Unauthorized(new { error = "The access token has no valid clinic." });
        if (pageNumber < 1 || pageSize is < 1 or > 100)
            return BadRequest(new { error = "pageNumber must be positive and pageSize must be between 1 and 100." });
        var documents = await patientService.GetDocumentsAsync(clinicId, patientId, pageNumber, pageSize, cancellationToken);
        return documents is null ? NotFound() : Ok(documents);
    }

    /// <summary>Creates a patient in the clinic associated with the authenticated user.</summary>
    [HttpPost]
    [ProducesResponseType<CreatedPatientResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<CreatedPatientResponse>> CreatePatient(
        [FromBody] CreatePatientRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetClinicId(out var clinicId)) return Unauthorized(new { error = "The access token has no valid clinic." });
        if (!TryGetUserId(out var userId)) return Unauthorized(new { error = "The access token has no valid user." });
        if (request.PersonalInformation is null
            || string.IsNullOrWhiteSpace(request.PersonalInformation.FirstName)
            || string.IsNullOrWhiteSpace(request.PersonalInformation.LastName))
            return BadRequest(new { error = "FirstName and LastName are required." });

        var response = await patientService.CreatePatientAsync(clinicId, userId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    private bool TryGetClinicId(out Guid clinicId) =>
        Guid.TryParse(User.FindFirstValue("clinic_id"), out clinicId);

    private bool TryGetUserId(out Guid userId)
    {
        var value = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out userId);
    }
}
