using Microsoft.AspNetCore.Http;

namespace SevenCrepee.Application.DTOs
{
    public sealed record UploadFileRequest(IFormFile File);
}
