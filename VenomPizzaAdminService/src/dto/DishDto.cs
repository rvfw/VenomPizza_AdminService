using System.ComponentModel.DataAnnotations;

namespace VenomPizzaAdminService.models;

public class DishDto: ProductDto
{
    public List<string> Ingredients { get; set; } = new List<string>();
    [Range(0, int.MaxValue,ErrorMessage ="Белки не могут быть отрицательного значения")]
    public float Proteins { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "Жиры не могут быть отрицательного значения")]
    public float Fats { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "Углеводы не могут быть отрицательного значения")]
    public float Carbohydrates { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "Каллории не могут быть отрицательного значения")]
    public float Calorific { get; set; }
    public List<string> Allergens { get; set; } = new List<string>();
    public DishDto(int id,string title) : base(id,title) { }

    public override void Validate()
    {
        base.Validate();
        var results = new List<ValidationResult>();
        var context = new ValidationContext(this);
        if (!Validator.TryValidateObject(this, context, results, true))
        {
            var errors = string.Join(", ", results.Select(x => x.ErrorMessage));
            throw new ValidationException(errors);
        }
    }
}
