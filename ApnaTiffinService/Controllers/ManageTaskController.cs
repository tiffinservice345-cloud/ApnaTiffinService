using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManageTaskController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public ManageTaskController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ================== CREATE ==================
        [HttpPost]
        public async Task<IActionResult> CreateManageTask(ManageTask model)
        {
            try
            {
                if (model == null || model.OrderScheduleId <= 0 || model.CheffMasterId <= 0)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                // 🔹 Check OrderSchedule exists
                var orderScheduleExists = await _context.OrderSchedules
                    .AnyAsync(x => x.Id == model.OrderScheduleId);

                if (!orderScheduleExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid OrderScheduleId"
                    });
                }

                // 🔹 Check CheffMaster exists
                var cheffExists = await _context.CheffMasters
                    .AnyAsync(x => x.Id == model.CheffMasterId);

                if (!cheffExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid CheffMasterId"
                    });
                }

                model.CreatedAt = DateTime.Now;

                _context.ManageTasks.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = ex.Message
                });
            }
        }

        // ================== GET ALL ==================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.ManageTasks
                    .Include(x => x.OrderSchedule)
                    .Include(x => x.CheffMaster)
                    .Include(x => x.AssignPickUps)
                    .ToListAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = ex.Message
                });
            }
        }

        // ================== GET BY ID ==================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.ManageTasks
                    .Include(x => x.OrderSchedule)
                    .Include(x => x.CheffMaster)
                    .Include(x => x.AssignPickUps)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "ManageTask not found"
                    });
                }

                return Ok(new
                {
                    Status = "OK",
                    Result = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = ex.Message
                });
            }
        }

        // ================== UPDATE ==================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateManageTask(int id, ManageTask model)
        {
            try
            {
                var existing = await _context.ManageTasks.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "ManageTask not found"
                    });
                }

                existing.OrderScheduleId = model.OrderScheduleId;
                existing.CheffMasterId = model.CheffMasterId;
                existing.Qty = model.Qty;
                existing.AmountPerItem = model.AmountPerItem;
                existing.Remark = model.Remark;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = existing
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = ex.Message
                });
            }
        }

        // ================== DELETE ==================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteManageTask(int id)
        {
            try
            {
                var existing = await _context.ManageTasks.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "ManageTask not found"
                    });
                }

                _context.ManageTasks.Remove(existing);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = "Deleted Successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = ex.Message
                });
            }
        }
    }
}