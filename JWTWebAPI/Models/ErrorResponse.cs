namespace JWTWebAPI.Models
{
    public class ErrorResponse
    {
        public string Message { get; set; }
        public string ErrorCode { get; set; } // Optional: For more specific error types

        public ErrorResponse(string message, string errorCode = null)
        {
            Message = message;
            ErrorCode = errorCode;
        }
    }
}
