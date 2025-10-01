using Microsoft.AspNetCore.Components;

namespace LowCode_App.Services
{
    public class ErrorHandlingService(NavigationManager navigationManager)
    {
        private readonly NavigationManager _navigationManager = navigationManager;    
        public void HandleError(int statusCode, string message = null)
        {
            var uri = $"/error/{statusCode}";
            if (!string.IsNullOrEmpty(message))
            {
                uri += $"?message={Uri.EscapeDataString(message)}";
            }
            _navigationManager.NavigateTo(uri);
        }
        
        public void HandleException(Exception ex)
        {
            var statusCode = GetStatusCodeFromException(ex);
            HandleError(statusCode, ex.Message);
        }
        
        private int GetStatusCodeFromException(Exception ex)
        {
            return ex switch
            {
                UnauthorizedAccessException => 401,
                HttpRequestException httpEx when httpEx.Message.Contains("404") => 404,
                HttpRequestException httpEx when httpEx.Message.Contains("401") => 401,
                HttpRequestException httpEx when httpEx.Message.Contains("403") => 403,
                _ => 500
            };
        }
    }
}