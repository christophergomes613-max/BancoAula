using BancoAula.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Middlewares;

public class ProblemDetailsMiddleware(RequestDelegate next, ILogger<ProblemDetailsMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao processar a requisição.");
            var status = ex is RegraNegocioException ? StatusCodes.Status400BadRequest : StatusCodes.Status500InternalServerError;
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            var problem = new ProblemDetails
            {
                Status = status,
                Title = status == 400 ? "Regra de negócio não atendida" : "Erro interno",
                Detail = status == 400 ? ex.Message : "Ocorreu um erro inesperado.",
                Instance = context.Request.Path
            };
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
