using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Trace;
using System;
using System.Net;

namespace IstikbalOdaTasarimAsistani.Filters
{
    //Global Hata Yönetimi
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;
        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }
        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "Beklenmeyen bir hata oluştu:{Message}", context.Exception.Message);
            var reponse = new
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Mesaj = "Sunucu tarafında beklenmeyen bir hata oluştu",
                Detay = context.Exception.Message,
                Tarih = DateTime.Now
            };
            context.Result = new ObjectResult(reponse)
            {
                StatusCode = (int)HttpStatusCode.InternalServerError
            };
            context.ExceptionHandled = true;
        }
    }
}
