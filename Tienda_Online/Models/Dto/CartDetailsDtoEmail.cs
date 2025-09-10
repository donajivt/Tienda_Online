namespace TiendaOnline.Models.Dto
{
    public class CartDetailsDtoEmail
    {
        public int CartDetailsId { get; set; }
        public int CartHeaderId { get; set; }
        public CartDetailsDtoEmail CartDetails { get; set; }
        public int ProductId { get; set; }
        public ProductDtoEmail ProductDto { get; set; }
        public int Count { get; set; }
    }
}
