using ChatBotAcaciaAPI.Validation;
using ChatBotAcaciaAPI.Validations;
using System.ComponentModel.DataAnnotations;

namespace ChatBotAcaciaAPI.Models
{
    public class FileUploadDto
    {
        [Required]
        [AllowedExtensions(new string[] { ".pdf", ".png", ".jpg", ".jpeg", ".tif", ".tiff", ".bmp" })]
        [MaxFileSize(10)]
        public List<IFormFile> Files { get; set; }
    }
}
