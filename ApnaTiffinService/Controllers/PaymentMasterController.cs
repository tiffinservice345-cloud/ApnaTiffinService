using ApnaTiffinService.ApplicationContext;
using ApnaTiffinServices.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentMasterController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public PaymentMasterController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ✅ GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.PaymentMasters
                .Include(x => x.OrderMaster)
                .ToListAsync();

            return Ok(data);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.PaymentMasters
                .Include(x => x.OrderMaster)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null)
                return NotFound("Payment not found");

            return Ok(data);
        }

        // ✅ CREATE
        [HttpPost]
        public async Task<IActionResult> Create(PaymentMaster model)
        {
            try
            {
                // Check OrderMaster exists
                var orderExists = await _context.OrderMasters
                    .AnyAsync(x => x.Id == model.OrderMasterId);

                if (!orderExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Message = "Invalid OrderMasterId"
                    });
                }

                model.CreatedAt = DateTime.Now;

                await _context.PaymentMasters.AddAsync(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Message = "Payment created successfully",
                    Result = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Message = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        // ✅ UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PaymentMaster model)
        {
            var existing = await _context.PaymentMasters.FindAsync(id);

            if (existing == null)
                return NotFound("Payment not found");

            existing.TransectionId = model.TransectionId;
            existing.OrderMasterId = model.OrderMasterId;
            existing.Amount = model.Amount;
            existing.PaymentType = model.PaymentType;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Payment updated successfully",
                data = existing
            });
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.PaymentMasters.FindAsync(id);

            if (data == null)
                return NotFound("Payment not found");

            _context.PaymentMasters.Remove(data);
            await _context.SaveChangesAsync();

            return Ok("Payment deleted successfully");
        }
    }
}