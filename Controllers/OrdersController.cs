using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementAssign.Controllers;
using OrderManagementAssign.Data;
using OrderManagementAssign.Models;

namespace OrderManagementAssign.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController:ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            order.UserName = User.Identity.Name;
            order.TotalAmount = order.Quantity * order.UnitPrice;
            _context.Add(order);
            await _context.SaveChangesAsync();
            return Ok(order);
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var user = User.Identity.Name;
            return Ok(await _context.Orders.Where(o => o.UserName == user).ToListAsync());
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Order Updated)
        {
            var order = await _context.Orders.FindAsync(id);
            if(order==null) return NotFound();

            if (order.UserName != User.Identity.Name) return Unauthorized();

            order.ProductName = Updated.ProductName;
            order.Quantity= Updated.Quantity;
            order.UnitPrice= Updated.UnitPrice; 
            order.TotalAmount= Updated.TotalAmount;
            await _context.SaveChangesAsync();
            return Ok(order);
        }

        [Authorize]
        [HttpDelete("{id}")]
        
        public async Task<IActionResult> Delete(int id)
        {
            var order=await _context.Orders.FindAsync(id);
            if(order==null) return NotFound();
            if (order.UserName != User.Identity.Name) return Unauthorized();
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return Ok("Order Deleted");
        }


    }
}
