using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;

namespace ApnaTiffinServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderScheduleController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public OrderScheduleController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ✅ GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.OrderMasters
                .Include(x => x.CustomerMaster)
                .Include(x => x.OrderSchedules)
                .Select(x => new
                {
                    x.Id,
                    x.AmountTotal,
                    x.NoOfSchedules,
                    x.DeliveryAddress,
                    x.ContactNo,
                    x.CreatedAt,

                    Customer = new
                    {
                        x.CustomerMaster.Id,
                        x.CustomerMaster.FullName
                    },

                    OrderSchedules = x.OrderSchedules.Select(os => new
                    {
                        os.Id,
                        os.ScheduleMasterId,
                        os.Amount,
                        os.CreatedAt
                    })
                })
                .ToListAsync();

            return Ok(new
            {
                Status = "OK",
                Result = data
            });
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.OrderMasters
                .Where(x => x.Id == id)
                .Include(x => x.CustomerMaster)
                .Include(x => x.OrderSchedules)
                .Select(x => new
                {
                    x.Id,
                    x.AmountTotal,
                    x.NoOfSchedules,
                    x.DeliveryAddress,
                    x.ContactNo,
                    x.CreatedAt,

                    Customer = new
                    {
                        x.CustomerMaster.Id,
                        x.CustomerMaster.FullName
                    },

                    OrderSchedules = x.OrderSchedules.Select(os => new
                    {
                        os.Id,
                        os.ScheduleMasterId,
                        os.Amount,
                        os.CreatedAt
                    })
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound("Order not found");

            return Ok(new
            {
                Status = "OK",
                Result = data
            });
        }

        // ✅ CREATE
        [HttpPost]
        public async Task<IActionResult> Create(OrderSchedule model)
        {
            try
            {
                model.CreatedAt = DateTime.Now;

                await _context.OrderSchedules.AddAsync(model);
                await _context.SaveChangesAsync();

                // Fetch inserted record with related data
                var data = await _context.OrderSchedules
                    .Include(os => os.OrderMaster)
                    .Include(os => os.ScheduleMaster)
                    .FirstOrDefaultAsync(os => os.Id == model.Id);

                return Ok(new
                {
                    Status = "OK",
                    Message = "OrderSchedule created successfully",
                    Result = data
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
        public async Task<IActionResult> Update(int id, OrderSchedule model)
        {
            var existing = await _context.OrderSchedules.FindAsync(id);

            if (existing == null)
                return NotFound("OrderSchedule not found");

            existing.OrderMasterId = model.OrderMasterId;
            existing.ScheduleMasterId = model.ScheduleMasterId;
            existing.Amount = model.Amount;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "OrderSchedule updated successfully",
                data = existing
            });
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.OrderSchedules.FindAsync(id);

            if (data == null)
                return NotFound("OrderSchedule not found");

            _context.OrderSchedules.Remove(data);
            await _context.SaveChangesAsync();

            return Ok("OrderSchedule deleted successfully");
        }
    }
}