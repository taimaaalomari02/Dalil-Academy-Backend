using Dalil_Academy.core.Storage;
using DalilAcademy.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.Infra.Storage
{
    public class LocalImageService : IImageService
    {
        private readonly string _folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "courses");
        private readonly string[] Allowed = [".jpg", ".jpeg", ".png", ".webp"];
        public async Task<string> SaveCourseImageAsync(Stream content, string fileName, long length)
        {
            if(length==0 || length>2*1024*1024)
                throw new InvalidFileException("File size must be less than 2MB");
            var ext = Path.GetExtension(fileName);
            if (!Allowed.Contains(ext))
                throw new InvalidFileException("Only JPG, JPEG, PNG, and WEBP files are allowed");
            Directory.CreateDirectory(_folder);
            var name = $"{Guid.NewGuid()}{ext}";
            await using var file = File.Create(Path.Combine(_folder, name));
            await content.CopyToAsync(file);
            return "/images/courses/" + name;
        }
       public void DeleteCourseImage(string? imageUrl)
        {
            if(string.IsNullOrEmpty(imageUrl))
                return;
            var path = Path.Combine(_folder,Path.GetFileName(imageUrl));
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
