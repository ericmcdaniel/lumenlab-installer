namespace LumenLabInstaller.Models
{
    public class DownloadResult
    {
        public string FilePath { get; }
        public long BytesWritten { get; }

        public DownloadResult(string filePath, long bytesWritten)
        {
            FilePath = filePath;
            BytesWritten = bytesWritten;
        }
    }
}