using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace VenomPizzaAdminService.attribute;

[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
public class CheckAdminRole : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue("Role", out var role))
        {
            context.Result = new BadRequestObjectResult(new
            {
                Error = "Необходима роль пользователя",
                Details = "Необходима авторизация через заголовок 'Role', содержащий роль пользователя"
            });
            return;
        }
        if (role!="Admin")
        {
            context.Result = new ObjectResult(new
            {
                Error = "Доступ запрещён",
                Details = "Необходима роль администратора"
            })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };;
            return;
        }

        context.HttpContext.Items["Role"] = role;
        base.OnActionExecuting(context);
    }
}