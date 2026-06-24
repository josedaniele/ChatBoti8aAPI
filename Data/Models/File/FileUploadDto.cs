using ChatBoti8aAPI.Validations;
using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models.File
{
    public class FileUploadDto
    {
        [Required]
        [AllowedExtensions([".pdf", ".xlsx", ".png", ".jpg", ".jpeg", ".tif", ".tiff", ".bmp"])]
        [MaxFileSize(10)]
        public List<IFormFile> Files { get; set; } = [];
        public List<bool> UseLayoutModes { get; set; } = [];
        public List<string> PhoneNumbers { get; set; } = [];
    }
}