using static TiendaOnline.Utility.Utilities;

namespace TiendaOnline.Models.Dto
{
    public class RequestDto
    {
        public ApiType ApiType { get; set; }
        public string Url { get; set; }
        public object Data { get; set; }
        public string AccessToek { get; set; }
        //Esta propiedad nos sirve para utilizarse a trabajar con documentos
        public ContentType ContentType { get; set; } = ContentType.Json;
    }
}
