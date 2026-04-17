namespace ApnaTiffinService.Model
{
    public class ResponseResult
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
    }
}
