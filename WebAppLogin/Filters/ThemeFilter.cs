using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace WebAppLogin.Filters
{
    public class ThemeFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Vérifier si c'est un contrôleur (et non une API)
            if (context.Controller is Controller controller)
            {
                // Récupérer le thème depuis les cookies
                var theme = context.HttpContext.Request.Cookies["theme"];

                // Si pas de cookie, utiliser "light" par défaut
                if (string.IsNullOrEmpty(theme))
                {
                    theme = "light";
                    context.HttpContext.Response.Cookies.Append("theme", theme,
                        new CookieOptions
                        {
                            Expires = DateTime.Now.AddYears(1),
                            HttpOnly = false
                        });
                }

                // Stocker dans ViewData (pas ViewBag dans un filtre)
                controller.ViewData["Theme"] = theme;
                controller.ViewData["IsDarkMode"] = theme == "dark";

                // OU utiliser ViewBag via dynamic (moins recommandé)
                controller.ViewBag.Theme = theme;
                controller.ViewBag.IsDarkMode = theme == "dark";
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Rien à faire après l'exécution
        }
    }
}