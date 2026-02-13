using Amazon.S3;
using Amazon.S3.Model;
using Amazon.Util.Internal;
using cy_api.Domain.Services.Helpers;
using cy_api.Infrastructure.Interfaces.Helpers;
using cy_api.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace cy_api.Infrastructure.Services.Helpers;

public class SpacesService : ISpacesService
{
    private readonly IAmazonS3 _s3;
    private readonly SpacesOptions _options;
    public SpacesOptions Options { get; }

    public SpacesService(IAmazonS3 s3, IOptions<SpacesOptions> options)
    {
        _s3 = s3;
        _options = options.Value;
        Options = options.Value;
    }
    
    
    public async Task<bool> PingAsync()
    {
        try
        {
            var response = await _s3.ListObjectsV2Async(new ListObjectsV2Request
            {
                BucketName = _options.Bucket,
                MaxKeys = 1,
            });

            return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
        }
        catch
        {
            return false;
        }
    }

    public async Task<string> UploadToImageSpaces(Stream fileStream, string originalFileName, string contentType, string key, CancellationToken ct = default)
    {
        if(!key.EndsWith('/'))
            key += "/";
        
        var extension = Path.GetExtension(originalFileName);
        var fileName = originalFileName.NormalizeString();
        
        var objectKey = $"{key}images/{fileName}";
        try
        {
            var request = new PutObjectRequest
            {
                BucketName = _options.Bucket,
                Key = objectKey,
                InputStream = fileStream,
                ContentType = contentType,
                CannedACL = S3CannedACL.PublicRead
            };
            
            await _s3.PutObjectAsync(request, ct);
            
            var url = $"https://{_options.Bucket}.{_options.Region}.cdn.digitaloceanspaces.com/{objectKey}";
            return url;
        }
        catch (AmazonS3Exception e)
        {
            Console.WriteLine("Error " + e.ErrorCode + e.Message + e.ResponseBody  );
            return String.Empty;
        }
    }

    public async Task<ICollection<string>> ListFoldersInArcadeSpaceAsync(string prefix, CancellationToken ct = default)
    {
        try
        {
            string fullPrefix = $"arcade/{prefix.TrimEnd('/')}/";
            
            var request = new ListObjectsV2Request
            {
                BucketName = _options.Bucket,
                Prefix = fullPrefix,
                Delimiter = "/",
                MaxKeys = 100
            };

            var result = new HashSet<string>();
            
            ListObjectsV2Response response;
            do
            {
                response = await _s3.ListObjectsV2Async(request, ct);
                
                foreach (var commonPrefix in response.CommonPrefixes)
                {
                    result.Add(commonPrefix);
                }
                
                request.ContinuationToken = response.ContinuationToken;

            } while (response.IsTruncated == true);

            return result;
        }
        catch (AmazonS3Exception ex)
        {
            Console.WriteLine("Error listing arcade folders: " + ex.Message);
            return Array.Empty<string>();
        }
    }

    public async Task<string> GetJsonDocumentAsStringAsync(string key, string docName, CancellationToken ct = default)
    {
        if(!key.EndsWith('/'))
            key += "/";

        try
        {
            var request = new GetObjectRequest
            {
                BucketName = _options.Bucket,
                Key = key + docName,
            };

            using var response = await _s3.GetObjectAsync(request, ct);
            using var reader = new StreamReader(response.ResponseStream);

            var json = await reader.ReadToEndAsync(ct);

            return json;
        }
        catch (AmazonS3Exception e)
        {
            Console.WriteLine(e.ErrorCode +  ": " + e.Message);
            return string.Empty;
        }
    }

    public async Task<bool> DeleteObjectAsync(string key, string objectName = "", CancellationToken ct = default)
    {
        try
        {
            if (!key.EndsWith("/"))
                key += "/";

            var listRequest = new ListObjectsV2Request
            {
                BucketName = _options.Bucket,
                Prefix = key + objectName,
            };

            ListObjectsV2Response listResponse;

            do
            {
                listResponse = await _s3.ListObjectsV2Async(listRequest, ct);

                if (listResponse.S3Objects.Any())
                {
                    var deleteRequest = new DeleteObjectsRequest
                    {
                        BucketName = _options.Bucket,
                        Objects = listResponse.S3Objects
                            .Select(o => new KeyVersion { Key = o.Key })
                            .ToList()
                    };

                    var deleteResponse = await _s3.DeleteObjectsAsync(deleteRequest, ct);

                    Console.WriteLine($"Deleted {deleteResponse.DeletedObjects.Count} objects");
                }

                listRequest.ContinuationToken = listResponse.ContinuationToken;

            } while (listResponse.IsTruncated == true);

            return true;
        }
        catch (AmazonS3Exception ex)
        {
            Console.WriteLine("Delete error: " + ex.Message);
            return false;
        }
    }
    
    public async Task<bool> AddManifestAsync(string key, string objectName, string content, CancellationToken ct = default)
    {
        try
        {
            if (!key.EndsWith("/"))
                key += "/";
            
            var fullKey = key + objectName;

            var putRequest = new PutObjectRequest
            {
                BucketName = _options.Bucket,
                Key = fullKey,
                ContentBody = content,
                ContentType = "application/json"
            };
            
            putRequest.Metadata["x-amz-meta-object-type"] = "manifest";
            putRequest.Metadata["x-amz-meta-added-by"] = "backend-service";
            putRequest.Metadata["x-amz-meta-created"] = DateTime.UtcNow.ToString("o");
            
            putRequest.Headers.CacheControl = "no-cache";

            var response = await _s3.PutObjectAsync(putRequest, ct);

            Console.WriteLine($"Uploaded object '{fullKey}' with status: {response.HttpStatusCode}");
            return true;
        }
        catch (AmazonS3Exception ex)
        {
            Console.WriteLine("AddManifestAsync error: " + ex.Message);
            return false;
        }
    }

}