namespace DotNetPractical.Data.Models
{
    public class ResponseModel
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public dynamic Data { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
