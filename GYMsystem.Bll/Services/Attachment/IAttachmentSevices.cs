using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GYMsystem.Bll.Services.Attachment
{
    public interface IAttachmentSevices
    {
        Task<string?> UploadAsync(Stream fileStream, string folderPath, string fileName, CancellationToken ct = default);
        bool Delete(string fileName,string folderName);
        (Stream stream, string cotecttype)? GetFileAsync(string fileName, string folderName);

    }
}
