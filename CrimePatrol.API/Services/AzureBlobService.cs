using Azure.Storage.Blobs;

namespace CrimePatrol.API.Services
{
    public class AzureBlobService
    {
        private readonly IConfiguration _config;

        public AzureBlobService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            var connectionString =
                _config["AzureBlobStorage:ConnectionString"];

            var containerName =
                _config["AzureBlobStorage:ContainerName"];

            var containerClient =
                new BlobContainerClient(
                    connectionString,
                    containerName);

            var blobClient =
                containerClient.GetBlobClient(
                    Guid.NewGuid() + "_" + file.FileName);

            using var stream =
                file.OpenReadStream();

            await blobClient.UploadAsync(
                stream,
                overwrite: true);

            return blobClient.Uri.ToString();
        }
    }
}