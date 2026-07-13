using GYMsystem.Bll.Services.Attachment;
using Microsoft.AspNetCore.Hosting;

public class AttachmentServices : IAttachmentSevices
{
    private readonly IWebHostEnvironment _web;

    private readonly long _MaxfileSize = 5 * 1024 * 1024;
    private readonly string[] _allowedExtention = [".jpg", ".jpeg", ".png"];

    public AttachmentServices(IWebHostEnvironment web)
    {
        _web = web;
    }

    public bool Delete(string fileName, string folderName)
    {
        try
        {
            var filePath = Path.Combine(_web.ContentRootPath,folderName, fileName);
            if(!File.Exists(filePath)) return false;
            File.Delete(filePath);
            return true;
        }
        catch(Exception ex) 
        {
            return false;
        }
    }

    public (Stream stream, string cotecttype)? GetFileAsync(string fileName, string folderName)
    {
        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;
        var filePath = Path.Combine(_web.ContentRootPath, folderName, fileName);
        if (!File.Exists(filePath)) return null;
        var stream =  new FileStream(filePath,FileMode.Open,FileAccess.Read); 
        var Extention = Path.GetExtension(filePath).ToLower();

        var ContentType = Extention switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg"  
           
        };
        return (stream, ContentType);
    }

    public async Task<string?> UploadAsync(Stream fileStream, string folderName, string fileName, CancellationToken ct = default)
    {
        if (fileStream == null || !fileStream.CanRead)
            return null;

        if (fileStream.Length == 0)
            return null;

        if (fileStream.Length > _MaxfileSize)
            return null;

        var extension = Path.GetExtension(fileName);

        if (string.IsNullOrWhiteSpace(extension) || !_allowedExtention.Contains(extension))
            return null;

        var uploadFolder = Path.Combine(_web.WebRootPath, folderName);
        Directory.CreateDirectory(uploadFolder);

        var storedFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadFolder, storedFileName);

        try
        {
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await fileStream.CopyToAsync(fs, ct);

            return storedFileName;
        }
        catch
        {
            return null;
        }
    }
}