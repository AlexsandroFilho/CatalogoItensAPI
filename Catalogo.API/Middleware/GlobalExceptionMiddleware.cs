using Catalogo.Application.Interfaces;
using System.Net;
using System.Text.Json;

namespace Catalogo.API.Middleware
{
    public class GlobalExceptionMiddleware
    {

        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAuditService auditService)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await auditService.RegistrarLog(
                    action: "ERRO_SISTEMA",
                    userId: context.User.Identity?.Name ?? "Sistema",
                    payload: $"Erro Crítico: {ex.Message} em {context.Request.Path}"
                );

                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Ocorreu um erro interno no servidor.",
                Detailed = exception.Message
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }

}
