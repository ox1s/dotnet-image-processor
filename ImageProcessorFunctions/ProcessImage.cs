using System;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace ImageProcessorFunctions;

public class ProcessImage(ILogger<ProcessImage> logger)
{
    [Function("handle-image-proccesing")]
    public async Task HandleImageProcessing(
        [QueueTrigger("image-tasks-queue", Connection = "AzureWebJobsStorage")] QueueMessage message)
    {
        logger.LogInformation($"HandleImageProcessing: {message}");

        var blobName = message.BlobName;
        var newName = $"thubm_{blobName}";
        var sourceContainerName = "raw-images";

        var connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

        var blobServiceClient = new BlobServiceClient(connectionString);
        var containerClient = blobServiceClient.GetBlobContainerClient("thumbnails");
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

        var sourceContainerClient = blobServiceClient.GetBlobContainerClient(sourceContainerName);
        var sourceClient = new BlobClient(connectionString, sourceContainerName, blobName);

        await containerClient.UploadBlobAsync(newName, await sourceClient.OpenReadAsync());
        await sourceContainerClient.DeleteBlobAsync(message.BlobName);
    }
}
