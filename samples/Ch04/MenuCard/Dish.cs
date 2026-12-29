namespace MenuCard;

// Egy étel. A tulajdonságok nevére a MainPage.xaml sablonja hivatkozik: {Binding Name}.
public class Dish
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int Price { get; set; }
    public bool IsVegetarian { get; set; }
}
