using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureCodeReviewExercise.Data;
using SecureCodeReviewExercise.Models;
using System.Security.Claims;

namespace SecureCodeReviewExercise.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(ApplicationDbContext context, ILogger<DocumentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost("upload")]
    public async Task<ActionResult<Document>> UploadDocument(IFormFile file, bool isConfidential = false)
    {
        
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file provided");
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        
        var uploadPath = Path.Combine("/tmp/uploads", file.FileName);
        var directoryPath = Path.GetDirectoryName(uploadPath);
        
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath!);
        }

        using (var stream = new FileStream(uploadPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var document = new Document
        {
            UserId = userId,
            FileName = file.FileName,
            FilePath = uploadPath,
            ContentType = file.ContentType,
            FileSize = file.Length,
            IsConfidential = isConfidential,
            UploadedAt = DateTime.UtcNow
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"User {userId} uploaded file: {file.FileName} to {uploadPath} - Confidential: {isConfidential}");

        return CreatedAtAction(nameof(GetDocument), new { id = document.Id }, document);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Document>> GetDocument(int id)
    {
        var document = await _context.Documents.FindAsync(id);
        
        if (document == null)
        {
            return NotFound();
        }

        return Ok(document);
    }

    [HttpGet("{id}/download")]
    public async Task<ActionResult> DownloadDocument(int id)
    {
        var document = await _context.Documents.FindAsync(id);
        
        if (document == null)
        {
            return NotFound();
        }

        if (!System.IO.File.Exists(document.FilePath))
        {
            return NotFound("File not found on disk");
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(document.FilePath);
        
        return File(fileBytes, document.ContentType, document.FileName);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Document>>> GetDocuments()
    {
        var documents = await _context.Documents.ToListAsync();
        
        return Ok(documents);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteDocument(int id)
    {
        var document = await _context.Documents.FindAsync(id);
        
        if (document == null)
        {
            return NotFound();
        }

        
        try
        {
            if (System.IO.File.Exists(document.FilePath))
            {
                System.IO.File.Delete(document.FilePath);
            }
        }
        catch
        {
            // Ignore file deletion errors - another vulnerability
        }

        _context.Documents.Remove(document);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
