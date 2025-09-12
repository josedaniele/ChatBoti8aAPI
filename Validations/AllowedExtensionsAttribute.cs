using System.ComponentModel.DataAnnotations;

namespace ChatBotAcaciaAPI.Validations
{
    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;

        public AllowedExtensionsAttribute(string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var files = value as List<IFormFile>;
            if (files != null)
            {
                foreach (var file in files)
                {
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!_extensions.Contains(extension))
                    {
                        return new ValidationResult(
                            $"Archivo {file.FileName} no permitido. Solo se aceptan: {string.Join(", ", _extensions)}"
                        );
                    }
                }
            }

            return ValidationResult.Success;
        }
    }
}
