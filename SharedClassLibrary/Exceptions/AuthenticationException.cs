namespace LowCode_App.Models
{
    public class AuthenticationException : Exception
    {
        public int StatusCode { get; } = 401;
        public AuthenticationException(string message) : base(message) { }
    }

    public class AuthorizationException : Exception
    {
        public int StatusCode { get; } = 403;
        public AuthorizationException(string message) : base(message) { }
    }

    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public ApiException(int statusCode, string message) : base(message) 
        {
            StatusCode = statusCode;
        }
    }
}