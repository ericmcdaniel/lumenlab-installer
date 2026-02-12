using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LumenLabInstaller.Models;

namespace LumenLabInstaller.Services
{
    public interface IBinaryDownloadService
    {
        Task<DownloadResult> DownloadAsync(Uri uri, string destinationPath, CancellationToken cancellationToken = default);
    }
}
