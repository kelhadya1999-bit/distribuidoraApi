using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Middlewares
{
    // Último recurso: cualquier excepción no prevista → 500 genérico (y se registra en el log)
    public class ErrorGeneralExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;
        private readonly ILogger<ErrorGeneralExceptionHandler> _logger;

        public ErrorGeneralExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<ErrorGeneralExceptionHandler> logger)
        {
            _problemDetailsService = problemDetailsService;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // El detalle completo va al log, nunca a la respuesta
            _logger.LogError(exception, "Error no controlado en {Metodo} {Ruta}",
                httpContext.Request.Method, httpContext.Request.Path);

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Error interno del servidor",
                    Detail = "Se ha producido un error inesperado. Inténtalo de nuevo más tarde."
                }
            });
        }
    }
}