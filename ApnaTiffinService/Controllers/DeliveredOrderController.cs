using ApnaTiffinService.ApplicationContext;
using ApnaTiffinServices.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveredOrderController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public DeliveredOrderController(ApplicationDBContext context)
        {
            _context = context;
        }

        // 1. GET: api/DeliveredOrder (List all delivered orders)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.OrderDelivered
                .Include(o => o.AssignOrder)
                    .ThenInclude(a => a.OrderSchedule)
                .OrderByDescending(o => o.deliveredDate)
                .ToListAsync();

            return Ok(new { Status = "OK", Result = data });
        }

        // 2. GET: api/DeliveredOrder/5 (Get specific delivery record)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _context.OrderDelivered
                .Include(o => o.AssignOrder)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (record == null)
                return NotFound(new { Status = "Fail", Message = "Record not found" });

            return Ok(new { Status = "OK", Result = record });
        }

        // 3. POST: api/DeliveredOrder (Mark an order as Delivered)
        [HttpPost]
        public async Task<IActionResult> Create(OrderDelivered model)
        {
            try
            {
                // Check if the assigned order exists
                var assignExists = await _context.AssignOrders.AnyAsync(a => a.Id == model.AssignOrderId);
                if (!assignExists)
                    return BadRequest(new { Status = "Fail", Message = "Invalid Assignment ID" });

                // Check if already marked as delivered to avoid duplicates
                var alreadyDelivered = await _context.OrderDelivered.AnyAsync(a => a.AssignOrderId == model.AssignOrderId);
                if (alreadyDelivered)
                    return BadRequest(new { Status = "Fail", Message = "Order already marked as delivered" });

                model.deliveredDate = DateTime.Now; // Ensure server time is used
                _context.OrderDelivered.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new { Status = "OK", Message = "Order marked as Delivered successfully", Result = model });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Message = ex.Message });
            }
        }

        // 4. PUT: api/DeliveredOrder/5 (Update delivery details)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, OrderDelivered model)
        {
            if (id != model.Id) return BadRequest();

            _context.Entry(model).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { Status = "OK", Message = "Update Successful" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.OrderDelivered.Any(e => e.Id == id)) return NotFound();
                throw;
            }
        }

        // 5. DELETE: api/DeliveredOrder/5 (Remove delivery record)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _context.OrderDelivered.FindAsync(id);
            if (record == null) return NotFound();

            _context.OrderDelivered.Remove(record);
            await _context.SaveChangesAsync();

            return Ok(new { Status = "OK", Message = "Record deleted" });
        }
    }
}