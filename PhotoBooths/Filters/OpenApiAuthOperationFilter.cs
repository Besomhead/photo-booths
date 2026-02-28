using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PhotoBooths.Filters
{
    public class OpenAPIAuthOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var endpointAttributes = context.ApiDescription.CustomAttributes();

            var controllerAttributes =
                (context.ApiDescription.ActionDescriptor as ControllerActionDescriptor)?
                    .ControllerTypeInfo
                    .GetCustomAttributes(inherit: true)
                ?? Array.Empty<object>();

            var hasAllowAnonymous =
                endpointAttributes.OfType<AllowAnonymousAttribute>().Any();

            if (hasAllowAnonymous)
            {
                operation.Security = null;
                return;
            }

            var hasAuthorize =
                endpointAttributes.OfType<AuthorizeAttribute>().Any()
                || controllerAttributes.OfType<AuthorizeAttribute>().Any();

            if (!hasAuthorize)
            {
                return;
            }

            operation.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("bearer", context.Document)] = []
                }
            ];
        }
    }
}