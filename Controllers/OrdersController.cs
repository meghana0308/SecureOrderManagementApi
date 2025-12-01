using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureOrderManagementApi.Data;
using SecureOrderManagementApi.Models;

namespace SecureOrderManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE
        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            order.UserName = User.Identity?.Name;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Order created successfully", order });
        }

        // READ (all orders for logged-in user)
        [HttpGet("all")]
        public async Task<IActionResult> GetOrders()
        {
            var userName = User.Identity?.Name;
            var orders = await _context.Orders
                                       .Where(o => o.UserName == userName)
                                       .ToListAsync();
            return Ok(orders);
        }

        // GET /api/orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null || order.UserName != User.Identity?.Name)
                return NotFound("Order not found or not authorized");

            return Ok(order);
        }


        // UPDATE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateOrder(int id, Order updatedOrder)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null || order.UserName != User.Identity?.Name)
                return NotFound("Order not found or not authorized");

            order.ItemName = updatedOrder.ItemName;
            order.Quantity = updatedOrder.Quantity;
            order.UnitPrice = updatedOrder.UnitPrice;

            await _context.SaveChangesAsync();
            return Ok(order);
        }

        // DELETE
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null || order.UserName != User.Identity?.Name)
                return NotFound("Order not found or not authorized");

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Order deleted successfully" });
        }

    }
}
