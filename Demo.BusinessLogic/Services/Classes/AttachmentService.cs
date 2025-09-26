using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Demo.BusinessLogic.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
         List<string> allowedExtentions = new List<string>()
        {
            ".png" ,".jpg",".jpeg"
        };
        const int maxSixe = 2 * 1024 * 1024;
        public string? Uploade(IFormFile file, string folderName)
        {
            // 1. Check Extention
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtentions.Contains(extension)) return null;


            // 2. Check Size
            if (file.Length > maxSixe || file.Length == 0) return null;
            

            // 3. Get Located Folder Path
            var folderpath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","Files",folderName);
            // 4. Get File Name (Make File Name)
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            // 5. Get File Paht
            var filePath = Path.Combine(folderpath,fileName);
            // 6. Create File Stream
            using FileStream fs = new FileStream(filePath, FileMode.Create);
            // 7. Copy to FileStream
            file.CopyTo(fs);
            // 8. return file name
            return fileName;
        }
        public bool Delete(string folderName, string fileName)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName);
            var fullPath = Path.Combine(folderPath, fileName);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }
            return false;
        }
    }
}
