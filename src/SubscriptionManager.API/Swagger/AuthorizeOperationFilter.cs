using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SubscriptionManager.API.Swagger;

public sealed class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Responses is { } responses)
        {
            foreach (var statusCode in new[] { "400", "401", "404", "409" })
            {
                if (!responses.TryGetValue(statusCode, out var response) ||
                    response?.Content is not { Count: > 0 } content)
                {
                    continue;
                }

                var schema = content.Values
                    .Select(mediaType => mediaType.Schema)
                    .FirstOrDefault(candidate => candidate is not null);

                content.Clear();
                content["application/problem+json"] = new OpenApiMediaType
                {
                    Schema = schema
                };
            }
        }

        var controllerAttributes = context.MethodInfo.DeclaringType?
            .GetCustomAttributes(inherit: true)
            .OfType<IAuthorizeData>() ?? [];

        var actionAttributes = context.MethodInfo
            .GetCustomAttributes(inherit: true)
            .OfType<IAuthorizeData>();

        var allowsAnonymous = context.MethodInfo.DeclaringType?
            .GetCustomAttributes(inherit: true)
            .OfType<IAllowAnonymous>()
            .Any() == true || context.MethodInfo
            .GetCustomAttributes(inherit: true)
            .OfType<IAllowAnonymous>()
            .Any();

        if (allowsAnonymous || !controllerAttributes.Concat(actionAttributes).Any())
        {
            return;
        }

        var bearerScheme = new OpenApiSecuritySchemeReference("Bearer", context.Document);

        operation.Security =
        [
            new OpenApiSecurityRequirement
            {
                [bearerScheme] = []
            }
        ];
    }
}
