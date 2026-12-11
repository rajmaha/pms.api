using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    public class ErrorController : Controller
    {
        [AcceptVerbs("GET", "POST", "PUT", "DELETE")]
        [Route("/error-local-development")]
        public IActionResult ErrorLocalDevelopment(
        [FromServices] IWebHostEnvironment webHostEnvironment)
        {
            if (webHostEnvironment.EnvironmentName != "Development")
            {
                throw new InvalidOperationException(
                    "This shouldn't be invoked in non-development environments.");
            }

            var context = HttpContext.Features.Get<IExceptionHandlerFeature>();

            return Problem(
                detail: context.Error.StackTrace,
                title: (context.Error.InnerException == null || string.IsNullOrEmpty(context.Error.InnerException.Message)) ? context.Error.Message : context.Error.InnerException.Message);
        }

        [AcceptVerbs("GET", "POST", "PUT", "DELETE")]
        [Route("/error")]
        public IActionResult Error() => Problem();
    }
}
