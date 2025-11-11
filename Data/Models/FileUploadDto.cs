using ChatBoti8aAPI.Validations;
using System.ComponentModel.DataAnnotations;

namespace ChatBoti8aAPI.Data.Models
{
    public class FileUploadDto
    {
        [Required]
        [AllowedExtensions(new string[] { ".pdf", ".xlsx", ".png", ".jpg", ".jpeg", ".tif", ".tiff", ".bmp" })]
        [MaxFileSize(10)]
        public List<IFormFile> Files { get; set; }
        public List<bool> UseLayoutModes { get; set; } = new();
    }
}