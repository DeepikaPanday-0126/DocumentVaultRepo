using DocumentVaultAPI.Business.Interfaces;
using DocumentVaultAPI.Data;
using DocumentVaultAPI.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace DocumentVaultAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _docService;

        public DocumentsController(IDocumentService docService)
        {
            _docService = docService;
        }

        [HttpGet("folder/{folderId}")]
        public IActionResult GetByFolder(int folderId)
        {
            return Ok(_docService.GetDocumentsByFolder(folderId));
        }

        [HttpGet("{docId}")]
        public IActionResult GetDoc(int docId)
        {
            var doc = _docService.GetDocument(docId);
            if (doc == null) return NotFound();
            return Ok(doc);
        }

        [HttpGet("{docId}/versions")]
        public IActionResult GetVersions(int docId)
        {
            return Ok(_docService.GetVersions(docId));
        }

        [HttpGet("{docId}/latest")]
        public IActionResult GetLatest(int docId)
        {
            var latestDoc = _docService.GetLatestDocument(docId);
            if (latestDoc == null)
                return NotFound(new { message = "Document not found" });

            // Return metadata + file download link (or just metadata if you want)
            return Ok(new
            {
            
                latestDoc.FileName,
                latestDoc.FolderId,
                latestDoc.CreatedAt
            });
        }


        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public IActionResult Upload([FromForm] UploadDocumentDto dto)
        {
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
            var originalName = Path.GetFileNameWithoutExtension(dto.File.FileName);
            var extension = Path.GetExtension(dto.File.FileName);
            var uniqueName = $"{originalName}_{DateTime.Now:yyyyMMdd_HHmmss}{extension}";


            var filePath = Path.Combine(uploads, uniqueName);
            using var stream = new FileStream(filePath, FileMode.Create);
            dto.File.CopyTo(stream);

            var doc = new Document
            {
                FolderId = dto.FolderId,
                FileName = uniqueName,
                LatestPath = filePath
            };
           

            _docService.CreateDocument(doc, uniqueName, dto.UserId);
            return Ok(new { message = "Document uploaded successfully" });
        }

        [HttpPost("{docId}/upload-version")]
        [Consumes("multipart/form-data")]
        public IActionResult UploadVersion(int docId, [FromForm] UploadVersionDto dto)
        {
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var originalName = Path.GetFileNameWithoutExtension(dto.File.FileName);
            var extension = Path.GetExtension(dto.File.FileName);
            var uniqueName = $"{originalName}_{DateTime.Now:yyyyMMdd_HHmmss}{extension}";


            var filePath = Path.Combine(uploads, uniqueName);
            using var stream = new FileStream(filePath, FileMode.Create);
            dto.File.CopyTo(stream);
           

            _docService.UploadNewVersion(docId, uniqueName, dto.UserId);
            return Ok(new { message = "New version uploaded successfully" });
        }

        [HttpGet("documents/{filename}")]
        public IActionResult GetDocument(string filename)
        {
            var filePath = Path.Combine("docs", filename);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var mimeType = "text/plain"; // adjust based on file type
            var fileBytes = System.IO.File.ReadAllBytes(filePath);

            return File(fileBytes, mimeType, filename);
        }


    }

}
