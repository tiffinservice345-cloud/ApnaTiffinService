
namespace ApnaTiffinServices.Model
{
    public class ResponseResult
    {
        public ResponseResult(string status, object? result = null)
        {
            Status = status;
            Result = result;
        }

        // ✅ properties
        public string Status { get; set; } = string.Empty;
        public object? Result { get; set; }
       
    }
}