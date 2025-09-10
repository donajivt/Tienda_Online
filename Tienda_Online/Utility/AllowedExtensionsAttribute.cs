using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Utility
{
    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;
        public AllowedExtensionsAttribute(string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                Console.WriteLine($"Extension extraida: '{extension}'");

                if (!_extensions.Contains(extension))
                {
                    return new ValidationResult($"La extensión '{extension}' no está permitida");
                }
            }
            return ValidationResult.Success;
        }

    }
}
