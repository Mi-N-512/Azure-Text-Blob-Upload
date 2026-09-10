using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.WindowsAzure.Storage;
using Newtonsoft.Json;
using Microsoft.WindowsAzure.Storage.Blob;

namespace FunctionToBlobStorage
{
    public static class DataToBlob
    {
        [FunctionName("DataToBlob")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Upload data to Azure Blob Storage.");

            string data = req.Query["data"];

            if(string.IsNullOrEmpty(data))
            {
                return new BadRequestObjectResult("Pass blob data in the query like this: ?data=yourText");
            }

            string connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

            string blobName = $"file-{Guid.NewGuid()}.txt";
            try
            {
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(connectionString);
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
                                                                                //Your name of container
                CloudBlobContainer container = blobClient.GetContainerReference("Projectcontainertest");
                await container.CreateIfNotExistsAsync();
                container.SetPermissionsAsync(new BlobContainerPermissions { PublicAccess = BlobContainerPublicAccessType.Blob });

                CloudBlockBlob blockBlob = container.GetBlockBlobReference(blobName);
                using(MemoryStream ms = new MemoryStream())
                {
                    StreamWriter writer = new StreamWriter(ms);
                    writer.Write(data);
                    writer.Flush();
                    ms.Position = 0;
                    await blockBlob.UploadFromStreamAsync(ms);
                }
                return new OkObjectResult($"'{blobName}' uploaded successfully.");
            }
            catch (Exception ex) 
            {
                log.LogError(ex, "Error uploading data to Blob Storage.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
    }
}


//?data={text}