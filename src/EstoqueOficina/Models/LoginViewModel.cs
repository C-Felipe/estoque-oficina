using System.ComponentModel.DataAnnotations;

namespace EstoqueOficina.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o usuário.")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;
}
