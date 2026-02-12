using LumenLabInstaller.Models;

namespace LumenLabInstaller.Services
{
    public class BinaryDownloadService : IBinaryDownloadService
    {
        private readonly HttpClient _httpClient;

        public BinaryDownloadService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DownloadResult> DownloadAsync(Uri uri,
                                                        string destinationPath,
                                                        CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength;

            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var fileStream = new FileStream(destinationPath,
                                                        FileMode.Create,
                                                        FileAccess.Write,
                                                        FileShare.None,
                                                        bufferSize: 8192,
                                                        useAsync: true);

            var buffer = new byte[8192];
            long totalRead = 0;
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                totalRead += bytesRead;
            }

            return new DownloadResult(destinationPath, totalRead);
        }
    }
}