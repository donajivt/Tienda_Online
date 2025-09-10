namespace TiendaOnline.Utility
{
    public class Utilities
    {
        public static string AuthAPIBase { get; set; }
        public static string ShoppingCartAPIBase { get; set; }
        public static string CouponAPIBase { get; set; }
        public static string OrderAPIBase { get; set; }
        public static string ProductAPIBase { get; set; }
        public const string TokenCookie = "JWTToken";
        public const string RoleAdmin = "ADMINISTRATOR";
        public const string RoleCustomer = "USER";

        public enum ApiType
        {
            GET,
            POST,
            PUT,
            DELETE
        }
        public enum ContentType
        {
            Json,
            MultipartFormData,
        }

        public const string Status_Pending = "PENDIENTE";
        public const string Status_Approved = "APROVADO";
        public const string Status_Completed = "COMPLETADO";
        public const string Status_ReadyForPickup = "LISTO PARA RECOGER";
        public const string Status_Refunded = "REFRESADO";
        public const string Status_Cancelled = "CANCELADO";
    }
}
