using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Demo.BusinessLogic.Services.Interfaces
{
    public interface IAttachmentService
    {
        //Upload
        public string? Uploade(IFormFile file, string folderName);
        //Delete
        public bool Delete(string folderName, string filePath);
    }
}
