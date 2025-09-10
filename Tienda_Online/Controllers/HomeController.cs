using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using Tienda_Online.Models;
using TiendaOnline.Models.Dto;
using TiendaOnline.Services.Contract;

namespace Tienda_Online.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;
        private readonly ICartService _cartService;

        public HomeController(ICartService cartService, IProductService productService,
            ILogger<HomeController> logger)
        {
            _productService = productService;
            _cartService = cartService;
            _logger = logger;

        }
        public async Task<IActionResult> Index()
        {
            List<ProductDto> list = new List<ProductDto>();
            ResponseDto response = await _productService.GetAllProductsAsync();
            if (response != null && response.IsSuccess)
            {
                list = JsonConvert.DeserializeObject<List<ProductDto>>(Convert.ToString(response.Result));
            }
            else
            {
                TempData["error"] = response?.Message;
            }

            return View(list);
        }

        [Authorize(Policy = "AdminPolicy")]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ProductDetails(int productId)
        {
            ProductDto model = new();

            ResponseDto response = await _productService.GetProductByIdAsync(productId);

            if (response != null && response.IsSuccess)
            {
                model = JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(response.Result));
            }
            else
            {
                TempData["error"] = response?.Message;
            }

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ActionName("ProductDetails")]
        public async Task<IActionResult> ProductDetails(ProductDto productDto)
        {
            // Obtenemos el userId
            string userId = User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            // Cargamos el carrito existente
            ResponseDto cartResponse = await _cartService.GetCartByUserIdAsync(userId);

            CartDto cartDto;
            if (cartResponse != null && cartResponse.IsSuccess && cartResponse.Result != null)
            {
                string jsonResult = JsonConvert.SerializeObject(cartResponse.Result);
                cartDto = JsonConvert.DeserializeObject<CartDto>(jsonResult);
            }
            else
            {
                // Si no hay carrito, creamos uno nuevo
                cartDto = new CartDto
                {
                    CartHeaderDto = new CartHeaderDto
                    {
                        UserId = userId
                    },
                    CartDetailsDtos = new List<CartDetailsDto>()
                };
            }

            if (cartDto.CartHeaderDto == null)
                cartDto.CartHeaderDto = new CartHeaderDto { UserId = userId };

            cartDto.CartHeaderDto.Name = cartDto.CartHeaderDto.Name ?? "Usuario Demo";
            cartDto.CartHeaderDto.Email = cartDto.CartHeaderDto.Email ?? "demo@correo.com";
            cartDto.CartHeaderDto.Phone = cartDto.CartHeaderDto.Phone ?? "1234567890";

            // Creamos el detalle del producto
            CartDetailsDto cartDetailsDto = new CartDetailsDto
            {
                ProductId = productDto.ProductId,
                Count = productDto.Count,
                CartHeader = new CartHeaderDto
                {
                    Name = cartDto.CartHeaderDto.Name,
                    Email = cartDto.CartHeaderDto.Email,
                    Phone = cartDto.CartHeaderDto.Phone,
                    UserId = userId,
                    CouponCode = cartDto.CartHeaderDto.CouponCode
                }
            };

            // Verificamos si ya existe este producto en el carrito
            var existingProduct = cartDto.CartDetailsDtos
                                      .FirstOrDefault(c => c.ProductId == productDto.ProductId);

            if (existingProduct != null)
            {
                // Si ya existe, solo sumamos la cantidad
                existingProduct.Count += productDto.Count;
            }
            else
            {
                // Creamos una nueva lista a partir del IEnumerable actual y agregamos el nuevo producto
                var newCartDetails = cartDto.CartDetailsDtos?.ToList() ?? new List<CartDetailsDto>();
                newCartDetails.Add(cartDetailsDto);
                cartDto.CartDetailsDtos = newCartDetails; // reasignamos al IEnumerable
            }


            // Actualizamos el carrito en el servicio
            ResponseDto response = await _cartService.UpsertCartAsync(cartDto);

            if (response != null && response.IsSuccess)
            {
                TempData["success"] = "El item fue agregado al carrito de compra";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["error"] = response?.Message;
            }

            return View(productDto);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int count = 1)
        {
            string userId = User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            // Buscar carrito del usuario
            ResponseDto cartResponse = await _cartService.GetCartByUserIdAsync(userId);

            CartDto cartDto;
            if (cartResponse != null && cartResponse.IsSuccess && cartResponse.Result != null)
            {
                string jsonResult = JsonConvert.SerializeObject(cartResponse.Result);
                cartDto = JsonConvert.DeserializeObject<CartDto>(jsonResult);
            }
            else
            {
                // Crear carrito nuevo
                cartDto = new CartDto
                {
                    CartHeaderDto = new CartHeaderDto
                    {
                        UserId = userId,
                        Name = "Usuario Demo",
                        LastName = "Apellido Demo",
                        Email = "demo@correo.com",
                        Phone = "1234567890"
                    },
                    CartDetailsDtos = new List<CartDetailsDto>()
                };
            }

            // Obtener info del producto
            var productResponse = await _productService.GetProductByIdAsync(productId);
            if (productResponse == null || !productResponse.IsSuccess)
                return Json(new { success = false, message = "Producto no encontrado" });

            var product = JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(productResponse.Result));

            // Verificar si el producto ya está en el carrito
            var existingProduct = cartDto.CartDetailsDtos
                .FirstOrDefault(c => c.ProductId == productId);

            if (existingProduct != null)
            {
                existingProduct.Count += count;
            }
            else
            {
                var newDetails = cartDto.CartDetailsDtos?.ToList() ?? new List<CartDetailsDto>();
                newDetails.Add(new CartDetailsDto
                {
                    ProductId = product.ProductId,
                    Count = count,
                    ProductDto = product,
                    CartHeader = cartDto.CartHeaderDto
                });
                cartDto.CartDetailsDtos = newDetails;
            }

            // Guardar en servicio
            var saveResponse = await _cartService.UpsertCartAsync(cartDto);

            if (saveResponse != null && saveResponse.IsSuccess)
                return Json(new { success = true, message = "Producto agregado al carrito" });

            return Json(new { success = false, message = saveResponse?.Message ?? "Error al agregar" });
        }

    }
}
