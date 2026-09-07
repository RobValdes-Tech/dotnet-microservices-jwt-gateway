using Microsoft.AspNetCore.Mvc;

namespace OrdersService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetOrders()
        {
            // Ejemplo práctico: Simulamos las órdenes del diagrama
            var orders = new[]
            {
                new { Id = 101, Item = "Laptop Dell", Price = 1200.00 },
                new { Id = 102, Item = "Mouse Ergonómico", Price = 45.00 }
            };

            return Ok(orders);
        }
    }
}
