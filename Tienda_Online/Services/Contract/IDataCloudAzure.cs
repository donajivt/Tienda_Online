using TiendaOnline.Models;

namespace TiendaOnline.Services.Contract
{
    public interface IDataCloudAzure
    {
        Task<CloudFileResult[]> UpLoadFiles(string container, IEnumerable<IFormFile> files);
        Task Delete(string path, string container);
    }
}
