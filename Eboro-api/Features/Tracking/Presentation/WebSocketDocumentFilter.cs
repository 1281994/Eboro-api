using System.Collections.Generic;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Eboro_api.Features.Tracking.Presentation
{
    /// <summary>
    /// Injects a synthetic WebSocket path into the OpenAPI document so the Swagger UI describes the ws/track contract.
    /// </summary>
    public class WebSocketDocumentFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            const string path = "/ws/track";

            if (swaggerDoc.Paths.ContainsKey(path))
            {
                return;
            }

            var operation = new OpenApiOperation
            {
                Summary = "WebSocket: real-time tracking",
                Description = "Upgrades the connection to a WebSocket that streams coordinate envelopes between roles.",
                Tags = new List<OpenApiTag> { new OpenApiTag { Name = "WebSockets" } },
                Responses = new OpenApiResponses
                {
                    ["101"] = new OpenApiResponse { Description = "Switching Protocols — WebSocket upgrade successful." },
                    ["400"] = new OpenApiResponse { Description = "Bad Request when the query parameters are invalid." }
                },
                Parameters = new List<OpenApiParameter>
                {
                    new OpenApiParameter
                    {
                        Name = "role",
                        In = ParameterLocation.Query,
                        Required = true,
                        Description = "Role that identifies the socket (e.g., Oficial or Gerente).",
                        Schema = new OpenApiSchema { Type = "string" }
                    },
                    new OpenApiParameter
                    {
                        Name = "userId",
                        In = ParameterLocation.Query,
                        Required = false,
                        Description = "Optional identifier for the connecting employee/user.",
                        Schema = new OpenApiSchema { Type = "string" }
                    }
                }
            };

            swaggerDoc.Paths[path] = new OpenApiPathItem
            {
                Description = "Initiates the WebSocket handshake for the live tracking channel.",
                Operations = new Dictionary<OperationType, OpenApiOperation>
                {
                    [OperationType.Get] = operation
                }
            };
        }
    }
}
