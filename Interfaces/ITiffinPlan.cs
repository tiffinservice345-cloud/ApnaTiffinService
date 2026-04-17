using ApnaTiffinService.Model;

namespace ApnaTiffinService.Interfaces
{
    public interface ITiffinPlan
    {
        Task<ResponseResult> GetAll();
        Task<ResponseResult> GetById(int id);
        Task<ResponseResult> Save(TiffinPlan model);
        Task<ResponseResult> Delete(int id);
    }
}
