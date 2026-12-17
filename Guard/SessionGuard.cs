using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mobix.Guard
{
    public class SessionAuthorizer : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                context.HttpContext.Response.StatusCode = 401;
                context.Result = new JsonResult(new { message = "Unauthorized" });
            }
        }
    }

    public class RoleAuthorizer : ActionFilterAttribute
    {
        private readonly string[] _roles;

        public RoleAuthorizer(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                context.HttpContext.Response.StatusCode = 401;
                context.Result = new JsonResult(new { message = "Unauthorized" });
                return;
            }

            var role = context.HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role) || !_roles.Contains(role))
            {
                context.HttpContext.Response.StatusCode = 403;
                context.Result = new JsonResult(new { message = "Forbidden: insufficient role permissions" });
            }
        }
    }

    public class BranchManagerAuthorizer : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                context.HttpContext.Response.StatusCode = 401;
                context.Result = new JsonResult(new { message = "Unauthorized" });
                return;
            }

            var role = context.HttpContext.Session.GetString("Role");
            var designation = context.HttpContext.Session.GetString("Designation");
            if (role != "Employee" || !string.Equals(designation, "Branch Manager", StringComparison.OrdinalIgnoreCase))
            {
                context.HttpContext.Response.StatusCode = 403;
                context.Result = new JsonResult(new { message = "Forbidden: Branch Manager access required" });
            }
        }
    }
}
