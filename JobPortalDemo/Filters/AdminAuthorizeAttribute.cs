using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobPortalDemo.Filters
{
	public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Check if the "Email" session is null (not authenticated)
            if (HttpContext.Current.Session["Email"] == null)
            {
                // If not authenticated, redirect to the Login page
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(new { controller = "Home", action = "Login" })
                );
            }

            base.OnActionExecuting(filterContext);
        }
    }
}