using DistribuidoraApi.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Middlewares
{
    // Convierte ReglaNegocioException en una respuesta ProblemDetails con su código HTTP
    public class ReglaNegocioExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;

        public ReglaNegocioExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // Si no es un error de negocio, este manejador no hace nada (lo tratará el siguiente)
            if (exception is not ReglaNegocioException ex)
            {
                return false;
            }

            httpContext.Response.StatusCode = ex.CodigoEstado;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = ex.CodigoEstado,
                    Title = ex.CodigoEstado switch
                    {
                        400 => "Solicitud no válida",
                        404 => "No encontrado",
                        409 => "Conflicto",
                        _ => "Error de negocio"
                    },
                    Detail = ex.Message
                }
            });
        }
    }
}