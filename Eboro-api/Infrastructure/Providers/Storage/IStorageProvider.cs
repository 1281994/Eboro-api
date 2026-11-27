namespace Eboro_api.Infrastructure.Providers.Storage
{
    using Microsoft.AspNetCore.Http;

    public interface IStorageProvider
    {
        Task<string> UploadFileAsync(IFormFile file, string folder, string cedula);
        Task<List<string>> UploadFilesAsync(IEnumerable<(IFormFile file, string folder, string cedula)> filesWithFolders);
        // update the files - returns the URLs of the resulting objects (existing or uploaded)
        Task<List<string>> UpdateFilesAsync(IEnumerable<(IFormFile file, string folder, string cedula)> filesWithFolders);
    }
}
