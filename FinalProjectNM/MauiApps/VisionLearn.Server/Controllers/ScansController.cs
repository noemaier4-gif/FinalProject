using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using VisionLearn.Server.DTOs;
using VisionLearn.Server.Services;

namespace VisionLearn.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/scans")]
public class ScansController : ControllerBase
{
    private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/webp" };

    private readonly IScanService _scans;
    private readonly long _maxImageBytes;

    public ScansController(IScanService scans, IConfiguration config)
    {
        _scans = scans;
        _maxImageBytes = config.GetValue("Storage:MaxImageBytes", 10L * 1024 * 1024);
    }

    [HttpPost]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<ActionResult<ScanDetailsDto>> Create(IFormFile image)
    {
        if (image is null || image.Length == 0)
        {
            return BadRequest(new { message = "לא נשלחה תמונה" });
        }

        if (image.Length > _maxImageBytes)
        {
            return BadRequest(new { message = "התמונה גדולה מדי" });
        }

        if (!AllowedContentTypes.Contains(image.ContentType.ToLowerInvariant()))
        {
            return BadRequest(new { message = "סוג הקובץ לא נתמך (JPG, PNG, WEBP בלבד)" });
        }

        try
        {
            await using var stream = image.OpenReadStream();
            var scan = await _scans.CreateScanAsync(User.GetUserId(), stream, Path.GetExtension(image.FileName));
            return CreatedAtAction(nameof(GetById), new { id = scan.Id }, scan);
        }
        catch (UnknownImageFormatException)
        {
            return BadRequest(new { message = "הקובץ אינו תמונה תקינה" });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<ScanSummaryDto>>> GetAll([FromQuery] string? search)
    {
        return Ok(await _scans.GetScansAsync(User.GetUserId(), search));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ScanDetailsDto>> GetById(int id)
    {
        var scan = await _scans.GetScanAsync(User.GetUserId(), id);
        return scan is null ? NotFound() : Ok(scan);
    }

    [HttpGet("{id:int}/image")]
    public async Task<IActionResult> GetImage(int id)
    {
        string? path = await _scans.GetImagePathAsync(User.GetUserId(), id);
        if (path is null || !System.IO.File.Exists(path))
        {
            return NotFound();
        }

        string contentType = Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        return PhysicalFile(path, contentType);
    }

    [HttpPut("{id:int}/feedback")]
    public async Task<ActionResult<ScanDetailsDto>> UpdateFeedback(int id, FeedbackRequestDto feedback)
    {
        if (!feedback.IsCorrect && string.IsNullOrWhiteSpace(feedback.CorrectedLabel))
        {
            return BadRequest(new { message = "כשהזיהוי שגוי צריך לכתוב מה באמת מופיע בתמונה" });
        }

        var scan = await _scans.UpdateFeedbackAsync(User.GetUserId(), id, feedback);
        return scan is null ? NotFound() : Ok(scan);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _scans.DeleteScanAsync(User.GetUserId(), id);
        return deleted ? NoContent() : NotFound();
    }
}
