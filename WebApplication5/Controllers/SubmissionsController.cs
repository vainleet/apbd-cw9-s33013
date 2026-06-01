using Microsoft.AspNetCore.Mvc;
using WebApplication5.DTOs;
using WebApplication5.Services;

namespace WebApplication5.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionService _submissionService;

    public SubmissionsController(SubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubmission([FromBody] CreateSubmissionDto dto)
    {
        var (result, error, statusCode) = await _submissionService.CreateSubmissionAsync(dto);

        if (error != null)
        {
            return statusCode switch
            {
                404 => NotFound(error),
                409 => Conflict(error),
                _ => BadRequest(error)
            };
        }

        return CreatedAtAction(nameof(CreateSubmission), new { id = result!.SubmissionId }, result);
    }

    [HttpPut("{idSubmission}/grade")]
    public async Task<IActionResult> GradeSubmission(int idSubmission, [FromBody] GradeSubmissionDto dto)
    {
        var (result, error, statusCode) = await _submissionService.GradeSubmissionAsync(idSubmission, dto);

        if (error != null)
            return statusCode == 404 ? NotFound(error) : BadRequest(error);

        return Ok(result);
    }

    [HttpDelete("{idSubmission}")]
    public async Task<IActionResult> DeleteSubmission(int idSubmission)
    {
        var (error, statusCode) = await _submissionService.DeleteSubmissionAsync(idSubmission);

        if (error != null)
            return statusCode == 404 ? NotFound(error) : BadRequest(error);

        return NoContent();
    }
}
