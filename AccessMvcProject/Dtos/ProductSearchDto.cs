using System.ComponentModel.DataAnnotations;

namespace AccessMvcProject.Dtos;

public class ProductSearchDto
{
    [Required(ErrorMessage = "Введіть назву товару")]
    public string ProductName { get; set; } = string.Empty;
}