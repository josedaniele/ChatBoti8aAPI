using System.ComponentModel.DataAnnotations;

namespace ChatBotAcaciaAPI.Validations
{
    public class MaxFileSizeAttribute:ValidationAttribute
    {
        private readonly int _maxFileSizeInMB;
        public MaxFileSizeAttribute(int maxFileSizeInMB)
        {
            _maxFileSizeInMB = maxFileSizeInMB;
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var files = value as IEnumerable<IFormFile>;

            if(files !=null)
            {
                foreach(var file in files)
                {
                    if (file.Length> _maxFileSizeInMB*1024*1024)
                    {
                        return new ValidationResult(
                            $"El archivo {file.FileName} excede el tamaño máximo permitido de {_maxFileSizeInMB} MB."
                        );
                    }
                }
            }
            return ValidationResult.Success;
        }
    }
}
