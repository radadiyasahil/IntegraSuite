using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Upload;
using Microsoft.Extensions.Configuration;

namespace IntegraSuite.Services
{
    public class GoogleDriveService
    {
        static string[] Scopes = { DriveService.Scope.DriveFile };
        static string ApplicationName = "IntegraSuite";
        private DriveService _driveService;
        private readonly string _credentialsPath;
        private readonly string _defaultFolderId;

        public GoogleDriveService(IConfiguration configuration)
        {
            _credentialsPath = configuration["GoogleDrive:CredentialsPath"] ?? "credentials.json";
            _defaultFolderId = configuration["GoogleDrive:DefaultFolderId"] ?? "";
            _driveService = InitializeService();
        }

        private DriveService InitializeService()
        {
            GoogleCredential credential;
            using (var stream = new FileStream(_credentialsPath, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream)
                    .CreateScoped(DriveService.ScopeConstants.DriveFile);
            }

            if (credential == null)
            {
                throw new InvalidOperationException("Failed to create Google Credential.");
            }

            var service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "IntegraSuite",
            });

            if (service == null)
            {
                throw new InvalidOperationException("Failed to initialize Google Drive service.");
            }

            return service;
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folderId = null)
        {
            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = fileName
            };

            // If a folderId is provided, set the Parents property
            if (!string.IsNullOrEmpty(folderId))
            {
                fileMetadata.Parents = new List<string> { folderId };
            }

            FilesResource.CreateMediaUpload request = _driveService.Files.Create(fileMetadata, fileStream, contentType);
            request.Fields = "id";

            IUploadProgress progress = await request.UploadAsync();

            if (progress.Status == UploadStatus.Failed)
            {
                throw new Exception($"File upload failed: {progress.Exception.Message}");
            }

            var file = request.ResponseBody;

            if (file == null)
            {
                throw new Exception("File upload failed: Response body is null");
            }

            return file.Id;
        }

        public async Task<Stream> DownloadFileAsync(string fileId)
        {
            try
            {
                var request = _driveService.Files.Get(fileId);
                var stream = new MemoryStream();
                await request.DownloadAsync(stream);
                stream.Position = 0;
                return stream;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to download file: {ex.Message}");
            }
        }

        public async Task<Google.Apis.Drive.v3.Data.File> GetFileMetadataAsync(string fileId)
        {
            try
            {
                var request = _driveService.Files.Get(fileId);
                return await request.ExecuteAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get file metadata: {ex.Message}");
            }
        }

        public async Task DeleteFileAsync(string fileId)
        {
            var request = _driveService.Files.Delete(fileId);
            await request.ExecuteAsync();
        }
    }
}

