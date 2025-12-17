using System.ComponentModel.DataAnnotations;
using WebAppLogin.Enums;


namespace WebAppLogin.ViewModels
{
    public class TodoEditVM
    {
        [Required(ErrorMessage = "Le libellé est obligatoire")]
        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        [Required]
        public State Statut { get; set; }
        public int Index { get; set; }

    }
}
