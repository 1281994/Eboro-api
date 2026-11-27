using Amazon.S3;
using Amazon.S3.Transfer;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using Eboro_api.Infrastructure.Providers.Storage.Configuration;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace Eboro_api.Infrastructure.Providers.Storage
{

    public class DigitalOceanStorageProvider : IStorageProvider
    {
        private readonly AwsSettings _awsSettings;

        public DigitalOceanStorageProvider(IOptions<AwsSettings> awsOptions)
        {
            _awsSettings = awsOptions.Value;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder, string cedula)
        {
            try
            {
                //verify if the cedula exists in the database
                var config = new AmazonS3Config
                {
                    ServiceURL = _awsSettings.ServiceUrl,
                    ForcePathStyle = true
                };

                var client = new AmazonS3Client(_awsSettings.AccessKey, _awsSettings.SecretKey, config);
                var transferUtility = new TransferUtility(client);

                var extension = Path.GetExtension(file.FileName);
                var uniqueId = Guid.NewGuid().ToString("N");
                var fullKey = $"prospects/documents/{folder}/prospect-{cedula}-{uniqueId}{extension}";

                using var stream = file.OpenReadStream();
                var request = new TransferUtilityUploadRequest
                {
                    InputStream = stream,
                    Key = fullKey,
                    BucketName = _awsSettings.BucketName,
                    ContentType = file.ContentType,
                    CannedACL = S3CannedACL.PublicRead
                };

                await transferUtility.UploadAsync(request);

                return $"{_awsSettings.CDN}/{fullKey}";
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error uploading file to DigitalOcean Spaces", ex);
            }
        }


        public async Task<List<string>> UploadFilesAsync(IEnumerable<(IFormFile file, string folder, string cedula)> filesWithFolders)
        {
            var urls = new List<string>();

            foreach (var (file, folder, cedula) in filesWithFolders)
            {
                var url = await UploadFileAsync(file, folder, cedula);
                urls.Add(url);
            }

            return urls;
        }
        // Endpoint to update files in DigitalOcean Spaces and return the resulting URLs

        public async Task<List<string>> UpdateFilesAsync(IEnumerable<(IFormFile file, string folder, string cedula)> filesWithFolders)
        {
            var resultingUrls = new List<string>();

            // Initialize S3 client once
            var config = new AmazonS3Config
            {
                ServiceURL = _awsSettings.ServiceUrl,
                ForcePathStyle = true
            };
            using var client = new AmazonS3Client(_awsSettings.AccessKey, _awsSettings.SecretKey, config);
            var transferUtility = new TransferUtility(client);

            foreach (var (file, folder, cedula) in filesWithFolders)
            {
                var prefix = $"prospects/documents/{folder}/prospect-{cedula}-";

                // list existing objects for this prospect (may be multiple versions/files)
                var listRequest = new ListObjectsV2Request
                {
                    BucketName = _awsSettings.BucketName,
                    Prefix = prefix
                };

                var listResp = await client.ListObjectsV2Async(listRequest);

                // read file into memory so we can compute MD5 and reuse stream for upload
                byte[] fileBytes;
                using (var ms = new MemoryStream())
                {
                    await file.OpenReadStream().CopyToAsync(ms);
                    fileBytes = ms.ToArray();
                }

                // compute MD5 hex (S3 ETag for single-part uploads is the hex MD5)
                string fileMd5Hex;
                using (var md5 = MD5.Create())
                {
                    fileMd5Hex = BitConverter.ToString(md5.ComputeHash(fileBytes)).Replace("-", "").ToLowerInvariant();
                }

                // try to find an existing object that is identical
                S3Object? matchingObject = null;
                // S3Objects can be null if no objects found, safeguard with empty list
                foreach (var obj in listResp.S3Objects ?? new List<S3Object>())
                {
                    var etag = (obj.ETag ?? "").Trim('"').ToLowerInvariant();

                    if (!string.IsNullOrEmpty(etag) && !etag.Contains('-'))
                    {
                        // single-part upload: compare ETag (md5) and size
                        if (etag == fileMd5Hex && obj.Size == fileBytes.Length)
                        {
                            matchingObject = obj;
                            break;
                        }
                    }
                    else
                    {
                        // multipart uploads have ETag containing '-' or missing md5; fallback to size comparison
                        if (obj.Size == fileBytes.Length)
                        {
                            matchingObject = obj;
                            break;
                        }
                    }
                }

                if (matchingObject != null)
                {
                    // file already exists and appears identical: reuse existing URL
                    resultingUrls.Add($"{_awsSettings.CDN}/{matchingObject.Key}");
                    Console.WriteLine($"Skipping upload for prospect {cedula} in folder {folder}: identical file already present (key={matchingObject.Key}).");
                    continue;
                }

                // if there are existing objects (but not identical), delete them before uploading
                if ((listResp.S3Objects?.Count ?? 0) > 0)
                {
                    foreach (var obj in listResp.S3Objects!)
                    {
                        try
                        {
                            var deleteRequest = new DeleteObjectRequest
                            {
                                BucketName = _awsSettings.BucketName,
                                Key = obj.Key
                            };
                            await client.DeleteObjectAsync(deleteRequest);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Warning: failed to delete existing object {obj.Key}: {ex.Message}");
                            // continue trying to upload anyway
                        }
                    }
                }

                // upload new file (use a unique key)
                var extension = Path.GetExtension(file.FileName);
                var uniqueId = Guid.NewGuid().ToString("N");
                var fullKey = $"prospects/documents/{folder}/prospect-{cedula}-{uniqueId}{extension}";

                using (var uploadStream = new MemoryStream(fileBytes, writable: false))
                {
                    var request = new TransferUtilityUploadRequest
                    {
                        InputStream = uploadStream,
                        Key = fullKey,
                        BucketName = _awsSettings.BucketName,
                        ContentType = file.ContentType,
                        CannedACL = S3CannedACL.PublicRead
                    };

                    await transferUtility.UploadAsync(request);
                }

                var uploadedUrl = $"{_awsSettings.CDN}/{fullKey}";
                resultingUrls.Add(uploadedUrl);

                Console.WriteLine($"Uploaded new file for prospect {cedula} to key {fullKey}");
            }

            return resultingUrls;
        }
    }
}
