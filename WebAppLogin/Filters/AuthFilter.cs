using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAppLogin.Filters
{
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {

            var isvalid = context.HttpContext.Session.GetString("IsValid");


            if (isvalid != "true")
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
                context.HttpContext.Items["AuthMessage"] = "Session is not valid. Please login.";
            }

            base.OnActionExecuting(context);
        }
    }
}
