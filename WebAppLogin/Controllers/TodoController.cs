using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebAppLogin.Filters;
using WebAppLogin.Services;
using WebAppLogin.ViewModels;
using WebAppLogin.Mappers;
using WebAppLogin.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;


namespace WebAppLogin.Controllers
{
    [TypeFilter(typeof(LogFilter))]
    public class TodoController : Controller
    {
        ISessionManagerService session;
        public TodoController(ISessionManagerService service)
        {
            this.session = service;
        }
        [AuthFilter]
        public IActionResult Index()
        {
            List<Todo> todos = session.Get<List<Todo>>("todo", HttpContext);

            if (todos == null)
            {
                todos = new List<Todo>(); // Liste vide au lieu de null
                ViewBag.count = 0;
            }
            else
            {
                ViewBag.count = todos.Count;
            }

            return View(todos); // Passez la liste à la vue
        }
        [AuthFilter]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        [AuthFilter]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            List<Todo> todolist;
            if (HttpContext.Session.GetString("todo") == null)
            {
                todolist = new List<Todo>();
            }
            else
            {
                todolist = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("todo"));
            }

            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            todolist.Add(todo);
            session.Add("todo", todolist, HttpContext);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit()
        {
            return View();  
            
        }
        [HttpPost]
        public IActionResult Update(TodoEditVM vm)
        {
            var todolist = session.Get<List<Todo>>("todo", HttpContext);

            if (vm.Index < 0 || vm.Index >= todolist.Count)
            {
                return NotFound();
            }

            todolist.RemoveAt(vm.Index);
            Todo todo = TodoMapper.GetTodoEditVMFromTodo(vm);
            todolist.Add(todo);
            session.Add("todo", todolist, HttpContext);
            return RedirectToAction(nameof(Index));  // Envoie un Todo, pas une liste

        }
        [HttpPost]
        public IActionResult Delete(TodoEditVM vm)
        {
            var todolist = session.Get<List<Todo>>("todo", HttpContext);

            if (vm.Index < 0 || vm.Index >= todolist.Count)
            {
                return NotFound();
            }
            todolist.RemoveAt(vm.Index);
            session.Add("todo", todolist, HttpContext);
            return RedirectToAction(nameof(Index));  // Envoie un Todo, pas une liste
        }
    }
}
