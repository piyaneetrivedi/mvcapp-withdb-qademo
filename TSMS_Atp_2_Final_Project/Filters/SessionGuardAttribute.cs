using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TSMS_Atp_2_Final_Project.Filters
{
    /// <summary>
    /// Replaces the per-controller OnActionExecuting session check of the old application:
    /// a request continues only when the session holds a Userid or a Password, otherwise
    /// it is redirected to Home/Index (the login page).
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SessionGuardAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ISession session = context.HttpContext.Session;
            if (session.GetString("Userid") != null || session.GetString("Password") != null)
            {
                base.OnActionExecuting(context);
            }
            else
            {
                context.Result = new RedirectToActionResult("Index", "Home", null);
            }
        }
    }
}
