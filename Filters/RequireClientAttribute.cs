
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ParcelTrack.Filters
{
    public class RequireClientAttribute : ActionFilterAttribute
    {
        // Runs before the controller action.
        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            // Retrieve the X-Client header.
            string? client = context.HttpContext.Request
                .Headers["X-Client"].FirstOrDefault();

            // Reject the request if the header is missing or empty.
            if (string.IsNullOrWhiteSpace(client))
            {
                context.Result = new BadRequestObjectResult(new
                {
                    message = "Say which program is calling: add an X-Client header"
                });

                return;
            }

            // Get the action name.
            string? actionName = context.ActionDescriptor
                .RouteValues["action"];

            // Log which program is calling which action.
            Console.WriteLine($"X-Client: {client} -> {actionName}");
        }

        // Runs after the controller action.
        public override void OnActionExecuted(
            ActionExecutedContext context)
        {
            string? actionName = context.ActionDescriptor
                .RouteValues["action"];

            Console.WriteLine($"{actionName} finished");
        }
    }
}
