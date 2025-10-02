using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.AttachementService
{
    public class AttachementService : IAttachementService
    {
        List<string> AllowedExtensions = [ ".jpg", ".jpeg", ".png"];
        const int maxSize = 2_097_152;

        public string? Upload(IFormFile file, string folderName)
        {
            //1-Check Extension
            var extension = Path.GetExtension(file.FileName);

            if(!AllowedExtensions.Contains(extension))
            {
                return null;
            }
            //2-Check Size
            if(file.Length==0 ||file.Length > maxSize)
            {
                return null;
            }
            //3- Get Located FolderPath
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", folderName);

            //4- Make Attachement Name Unique
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";

            //5- Get FilePath 
            var filePath = Path.Combine(folderPath, fileName);

            //6- Create File Stream To Copy File [Unmanaged]
            using FileStream FS = new FileStream(filePath, FileMode.Create);
            
            //7- Copy File To File Stream
            file.CopyTo(FS);

            //8- Return File Name To Store It In Database
            return fileName;
        }

        public bool Delete(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }
            else
            {
                File.Delete(filePath);
            }
            return true;
        }

    }
}
