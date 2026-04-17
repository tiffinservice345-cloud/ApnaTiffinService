using ApnaTiffinService.DBContextClass;
using ApnaTiffinService.Interfaces;
using ApnaTiffinService.Model;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Repositories
{
    public class TiffinPlanRepository : ITiffinPlan
    {
        private readonly ApplicationDbContext _context;

        public TiffinPlanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseResult> GetAll()
        {
            ResponseResult result = new ResponseResult();
            var data = await _context.TiffinPlans.ToListAsync();
            result.Data = data;
            result.IsSuccess = true;
            return result;
        }

        public async Task<ResponseResult> GetById(int id)
        {
            ResponseResult result = new ResponseResult();
            var data = await _context.TiffinPlans.FindAsync(id);
            result.Data = data;
            result.IsSuccess = true;
            return result;
        }

        public async Task<ResponseResult> Save(TiffinPlan model)
        {
            ResponseResult result = new ResponseResult();

            if (model.TiffinPlanId == 0)
                await _context.TiffinPlans.AddAsync(model);
            else
                _context.TiffinPlans.Update(model);

            await _context.SaveChangesAsync();

            result.IsSuccess = true;
            result.Message = "Saved Successfully";
            return result;
        }

        public async Task<ResponseResult> Delete(int id)
        {
            ResponseResult result = new ResponseResult();
            var data = await _context.TiffinPlans.FindAsync(id);

            if (data != null)
            {
                _context.TiffinPlans.Remove(data);
                await _context.SaveChangesAsync();
            }

            result.IsSuccess = true;
            result.Message = "Deleted Successfully";
            return result;
        }
    }
}
