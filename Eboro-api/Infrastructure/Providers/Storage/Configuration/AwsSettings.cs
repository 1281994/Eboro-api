namespace Eboro_api.Infrastructure.Providers.Storage.Configuration
{
    public class AwsSettings
    {
        public string? AccessKey { get; set; }
        public string? SecretKey { get; set; }
        public string? BucketName { get; set; }
        public string? ServiceUrl { get; set; }
        public string? CDN { get; set; }
    }
}
