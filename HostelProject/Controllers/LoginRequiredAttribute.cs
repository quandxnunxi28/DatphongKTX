//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;


//namespace HostelProject.Controllers
//{
//    public class LoginRequiredAttribute : ActionFilterAttribute
//    {
//        public override void OnActionExecuting(ActionExecutingContext context)
//        {
//            var role = context.HttpContext.Session.GetString("UserRoleName");

//            if (string.IsNullOrEmpty(role))
//            {
//                context.Result = new RedirectToActionResult("Login", "HostelUsers", null);
//            }
//        }
//    }
//}
