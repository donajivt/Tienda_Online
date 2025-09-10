namespace TiendaOnline.Models.Dto
{
    public class CartDtoEmail
    {
        public CartHeaderDtoEmail CartHeaderDto { get; set; }
        public IEnumerable<CartDetailsDtoEmail> CartDetailsDtos { get; set; }
    }
}
