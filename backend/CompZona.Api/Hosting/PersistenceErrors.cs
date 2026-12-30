using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using CompZona.Api.Features.Catalog;

namespace CompZona.Api.Hosting;

internal sealed class PersistenceErrors : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is CatalogValidationException invalid)
        {
            if (invalid.Code == "legacy_stale_version")
            {
                context.Result = new ConflictObjectResult(new { message = invalid.Message });
                context.ExceptionHandled = true;
                return;
            }
            context.Result = new ObjectResult(new { code = invalid.Code, message = invalid.Message })
            {
                StatusCode = invalid.Code switch
                {
                    "version_required" => StatusCodes.Status428PreconditionRequired,
                    "stale_version" or "duplicate_identity" => StatusCodes.Status409Conflict,
                    _ => StatusCodes.Status400BadRequest
                }
            };
            context.ExceptionHandled = true;
            return;
        }
        if (context.Exception is not DbUpdateException error)
            return;

        if (error.InnerException is PostgresException postgres &&
            postgres.ConstraintName is "IX_Products_SkuIdentity" or "IX_CartItems_CartId_ProductId")
        {
            context.Result = new ConflictObjectResult(new { code = "duplicate_identity", message = "Артикул або товар у кошику вже існує." });
            context.ExceptionHandled = true;
        }
        else if (error is DbUpdateConcurrencyException)
        {
            context.Result = new ConflictObjectResult(new { code = "stale_version", message = "Дані вже змінено. Оновіть сторінку." });
            context.ExceptionHandled = true;
        }
        else if (error.InnerException is PostgresException { SqlState: PostgresErrorCodes.CheckViolation })
        {
            context.Result = new BadRequestObjectResult(new { code = "invalid_values", message = "Перевірте ціну, кількість та залишки." });
            context.ExceptionHandled = true;
        }
    }
}
