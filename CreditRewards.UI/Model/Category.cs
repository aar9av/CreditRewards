namespace CreditRewards.UI.Model;

public class Category
{
    private string name = string.Empty;

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Category name cannot be blank.");
            name = value;
        }
    }

    public ImageSource? Logo { get; set; }

    public Category(string name, ImageSource? logo = null)
    {
        Name = name;
        Logo = logo;
    }
}
