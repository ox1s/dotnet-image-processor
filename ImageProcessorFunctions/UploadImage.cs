using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MimeMapping;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace ImageProcessorFunctions;

public class UploadImage(ILogger<UploadImage> logger)
{
    [Function("UploadImage")]
    public async Task<IActionResult> RunAsync(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req,
        CancellationToken cs)
    {
        logger.LogInformation("C# HTTP trigger function processed a request.");

        try
        {
            var form = await req.ReadFormAsync();
            var file = form.Files["file"];
            var nameOfFile = form.Files["name"];

            // var fileNameOnBlobStorage = $"{nameOfFile}-{Guid.NewGuid}";

            if (file == null || file.Length == 0)
            {
                return new BadRequestObjectResult("No file uploaded or file is empty.");
            }

            const long maxFileSize = 100 * 1024 * 1024; // 100 MB
            if (file.Length > maxFileSize)
            {
                return new BadRequestObjectResult($"File size exceeds the limit of {maxFileSize / (1024 * 1024)}MB.");
            }

            var contentType = MimeUtility.GetMimeMapping(file.FileName);

            var connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            var containerName = "raw-images";

            var blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

            // Generate Blob name with folder structure
            var folderPath = $"uploads/{DateTime.UtcNow:yyyyMMdd}";
            var blobName = $"{folderPath}/{Path.GetFileNameWithoutExtension(file.FileName)}_{DateTime.UtcNow:HHmmss}{Path.GetExtension(file.FileName)}";
            var blobClient = containerClient.GetBlobClient(blobName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = contentType });

            // Return success response
            return new OkObjectResult(new
            {
                Message = "File uploaded successfully",
                BlobUrl = blobClient.Uri.ToString()
            });

        }

        catch (Exception ex)
        {
            logger.LogError($"Error in UploadFileFunction: {ex.Message}");
            return new ObjectResult(new { Error = "File upload failed", Details = ex.Message })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }

    }
}
