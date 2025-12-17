using WebAppLogin.ViewModels;
using WebAppLogin.Models;


namespace WebAppLogin.Mappers
{
    public class TodoMapper
    {


        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut
            };
        }
        public static Todo GetTodoEditVMFromTodo(TodoEditVM vm)
        {
            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut,
                //Index = vm.Index
            };
        }
    }
}
