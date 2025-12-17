using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebAppLogin.ViewModels;
using WebAppLogin.Models;



namespace WebAppLogin.Controllers
{

    public class UsersController : Controller
    {
        [TypeFilter(typeof(LogFilter))]
        
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            if (vm.Username == "admin" && vm.Password == "admin")
            {
                //Authentification reussie
                //Stockage de l'information dans la session
                HttpContext.Session.SetString("IsValid", "true");
                //Redirection vers la page d'accueil
                return RedirectToAction("Index", "Todo");
            }
            else
            {
                //Echec d'authentification
                ModelState.AddModelError(string.Empty, "Invalid username or password");
            }
            HttpContext.Session.SetString("IsValid", "false");


            return RedirectToAction(nameof(Login)); ;
        }
    }
}
