using TiendaOnline.Models;
using TiendaOnline.Services.Contract;

namespace TiendaOnline.Services
{
    public class UpLoadFileLocal : IDataCloudAzure
    {
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UpLoadFileLocal(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        public Task Delete(string path, string container)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return Task.CompletedTask;
            }
            var fileName = Path.GetFileName(path);
            var directoryFile = Path.Combine(_env.WebRootPath, container, fileName);
            if (File.Exists(directoryFile))
            {
                File.Delete(directoryFile);
            }
            return Task.CompletedTask;
        }

        public async Task<CloudFileResult[]> UpLoadFiles(string container, IEnumerable<IFormFile> files)
        {
            var task = files.Select(async file =>
            {
                //obtenemos el nombre original del archivo
                var fileOriginName = Path.GetFileName(file.Name);
                //obtenemos la etensión del archivo
                var extension = Path.GetExtension(file.Name);
                //establecemos un nombre del archivo para que no se repita con un guid
                var newNameFile = $"{Guid.NewGuid()}{extension}";
                //creamos la carpeta
                string folder = Path.Combine(_env.WebRootPath, container);

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                string pathFile = Path.Combine(folder, newNameFile);
                using (var memoryStream  = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    var contenido = memoryStream.ToArray();
                    await File.WriteAllBytesAsync(pathFile, contenido);
                }

                //armamos la url 
                var url = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";
                var urlArchivo = Path.Combine(url, container, newNameFile).Replace("\\", "/");
                return new CloudFileResult
                {
                    URL = url,
                    Titulo = fileOriginName
                };
            });
            //cuando se termine todo el procesamiento
            var result = await Task.WhenAll(task);
            return result;
        }
    }
}
