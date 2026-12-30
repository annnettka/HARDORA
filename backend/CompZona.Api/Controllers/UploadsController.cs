using CompZona.Api.Features.AdminAuth;
using CompZona.Api.Features.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompZona.Api.Controllers;

[Authorize(Policy = AdminCredentials.Role)]
[ApiController]
[Route("api/uploads")]
public class UploadsController(IWebHostEnvironment env) : ControllerBase
{
    public sealed record DataUrlReq(string DataUrl);

    [HttpPost("data-url")]
    [RequestSizeLimit(ProductImage.MaxEncodedLength + 1024)]
    public async Task<IActionResult> UploadDataUrl([FromBody] DataUrlReq request, CancellationToken ct)
    {
        var url = request.DataUrl;
        var comma = url.IndexOf(',');
        if (comma is < 6 or > 80 || !url.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ||
            !url[..comma].EndsWith(";base64", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Bad data URL");

        var encoded = url[(comma + 1)..];
        if (encoded.Length > ProductImage.MaxEncodedLength)
            return StatusCode(StatusCodes.Status413PayloadTooLarge);

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(encoded);
        }
        catch (FormatException)
        {
            return BadRequest("Invalid base64");
        }

        if (bytes.Length > ProductImage.MaxBytes)
            return StatusCode(StatusCodes.Status413PayloadTooLarge);

        var mediaType = url[5..(comma - ";base64".Length)];
        var extension = ProductImage.GetExtension(mediaType, bytes);
        if (extension is null)
            return BadRequest("Upload a matching JPEG, PNG, WebP, GIF, AVIF or HEIC image.");

        var directory = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads");
        Directory.CreateDirectory(directory);
        var name = $"{Guid.NewGuid():N}{extension}";
        var destination = Path.Combine(directory, name);
        var temporary = destination + ".tmp";
        try
        {
            await System.IO.File.WriteAllBytesAsync(temporary, bytes, ct);
            System.IO.File.Move(temporary, destination);
        }
        finally
        {
            System.IO.File.Delete(temporary);
        }

        return Ok(new { url = $"/uploads/{name}" });
    }
}
