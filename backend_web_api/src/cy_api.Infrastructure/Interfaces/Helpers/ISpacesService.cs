using Amazon.S3.Model;
using Amazon.Util.Internal;
using cy_api.Infrastructure.Options;

namespace cy_api.Infrastructure.Interfaces.Helpers;

public interface ISpacesService
{
    Task<bool> PingAsync();
    Task<string> UploadToImageSpaces(Stream fileStream, string originalFileName, string contentType, string baseKey, CancellationToken ct = default);
    Task<ICollection<string>> ListFoldersInArcadeSpaceAsync(string prefix, CancellationToken ct = default);
    Task<string> GetJsonDocumentAsStringAsync(string key, string docName, CancellationToken ct = default);
    Task<bool> DeleteObjectAsync(string key, string objectName = "", CancellationToken ct = default);
    Task<bool> AddManifestAsync(string key, string objectName, string content, CancellationToken ct = default);
    SpacesOptions Options { get; }
}