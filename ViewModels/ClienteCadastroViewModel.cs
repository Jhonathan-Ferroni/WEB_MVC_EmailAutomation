using System.ComponentModel.DataAnnotations;

namespace WEB_MVC_EmailAutomation.ViewModels
{
    public class ClienteCadastroViewModel
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O email deve ser um endereço de email válido.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "A data de aniversário é obrigatória.")]
        [DataType(DataType.Date, ErrorMessage = "A data de aniversário deve ser uma data válida.")]
        public DateTime DataAniversario { get; set; }
    }
}
