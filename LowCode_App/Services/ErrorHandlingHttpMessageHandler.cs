using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LowCode_App.Services
{
    public class ErrorHandlingHttpMessageHandler(ErrorHandlingService errorService) : DelegatingHandler
    {
        private readonly ErrorHandlingService _errorService = errorService;    
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await base.SendAsync(request, cancellationToken);
                
                if (!response.IsSuccessStatusCode)
                {
                    _errorService.HandleError((int)response.StatusCode, 
                        $"HTTP Error: {response.StatusCode}");
                }
                
                return response;
            }
            catch (Exception ex)
            {
                _errorService.HandleException(ex);
                throw;
            }
        }
    }

    
}