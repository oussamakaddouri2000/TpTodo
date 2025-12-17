using System.ComponentModel.DataAnnotations;
using WebAppLogin.Enums;
namespace WebAppLogin.Models
{
    public class Todo
    {
        public string Libelle { get; set; }
        public string Description { get; set; }
        public DateTime DateLimite { get; set; }
        public State Statut { get; set; }

    }
}
