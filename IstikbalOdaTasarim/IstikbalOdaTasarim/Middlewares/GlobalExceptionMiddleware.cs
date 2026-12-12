using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace IstikbalOdaTasarimAsistani.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch(Exception ex) 
            {
                _logger.LogError(ex, "Sistemde beklenmeyen bir hata oluştu! İstek yolu {Path}", httpContext.Request.Path);
                await HandleExceptionAsync(httpContext, ex);
            }
        } 
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType= "application/json";
            context.Response.StatusCode=(int)HttpStatusCode.InternalServerError;

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Sistemde teknik bir hata oluştu. Lütfen daha sonra tekrar deneyiniz"
            };
            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        } 
    }
}
