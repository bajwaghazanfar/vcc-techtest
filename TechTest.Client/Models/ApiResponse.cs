namespace TechTest.Client.Models;

public class ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? ErrorMessage { get; init; }
    
    public static ApiResponse<T> Ok(T data) => new ApiResponse<T> { Success = true, Data = data };
    public static ApiResponse<T> Error(string message) => new ApiResponse<T> { Success = false, ErrorMessage = message };
}