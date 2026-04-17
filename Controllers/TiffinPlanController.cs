using ApnaTiffinService.Interfaces;
using ApnaTiffinService.Model;
using Microsoft.AspNetCore.Mvc;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiffinPlanController : ControllerBase
    {
        private readonly ITiffinPlan _repo;

        public TiffinPlanController(ITiffinPlan repo)
        {
            _repo = repo;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _repo.GetAll();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _repo.GetById(id);
            return Ok(result);
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save(TiffinPlan model)
        {
            var result = await _repo.Save(model);
            return Ok(result);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.Delete(id);
            return Ok(result);
        }
    }
}
