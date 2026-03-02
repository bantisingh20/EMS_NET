namespace API.Models
{
    public class ApiResponse<T>
    {
        public bool success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResponse<T> Success(T data, string message = "Success") =>
            new() { success = true, Message = message, Data = data };

        public static ApiResponse<T> Error(string message, List<string>? errors = null) =>
            new() { success = false, Message = message, Errors = errors };
    }
}
