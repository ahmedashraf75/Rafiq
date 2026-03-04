using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Rafiq.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.FileStorage
{
    public class LocalFileService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;

        public LocalFileService(IWebHostEnvironment env)
        {
            _env = env;
        }


        public async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            //this method make a signature to the file name 
            //and know the actual path 
            //and the pipe stream to enable you coping the file 
            //and return a relative path so it is dynamic with environment
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            var folderPath = Path.Combine(_env.ContentRootPath, "uploads", folderName);

            Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, fileName);

            using(var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return Path.Combine("uploads", folderName, fileName).Replace("\\", "/");
        }
    }
}
