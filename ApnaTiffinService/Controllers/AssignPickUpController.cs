using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignPickUpController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public AssignPickUpController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(AssignPickUp model)
        {
            try
            {
                if (model == null ||
                    model.ManageTaskId <= 0 ||
                    model.DeliveryBoyId <= 0)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                var manageTaskExists = await _context.ManageTasks
                    .AnyAsync(x => x.Id == model.ManageTaskId);

                var deliveryBoyExists = await _context.DeliveryBoys
                    .AnyAsync(x => x.Id == model.DeliveryBoyId);

                if (!manageTaskExists || !deliveryBoyExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid ManageTaskId or DeliveryBoyId"
                    });
                }

                model.CreatedAt = DateTime.Now;

                _context.AssignPickUps.Add(model);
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

        // ================= GET ALL =================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.AssignPickUps
                    .Include(x => x.ManageTask)
                    .Include(x => x.DeliveryBoy)
                    .Include(x => x.AssignPickUpPhotos)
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

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.AssignPickUps
                    .Include(x => x.ManageTask)
                    .Include(x => x.DeliveryBoy)
                    .Include(x => x.AssignPickUpPhotos)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "AssignPickUp not found"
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

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AssignPickUp model)
        {
            try
            {
                var existing = await _context.AssignPickUps.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "AssignPickUp not found"
                    });
                }

                existing.ManageTaskId = model.ManageTaskId;
                existing.DeliveryBoyId = model.DeliveryBoyId;
                existing.Remark = model.Remark;
                existing.PickupDate = model.PickupDate;
                existing.DeliveryDate = model.DeliveryDate;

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

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existing = await _context.AssignPickUps.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "AssignPickUp not found"
                    });
                }

                _context.AssignPickUps.Remove(existing);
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