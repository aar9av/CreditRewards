using CreditRewards.UI.Model;

namespace CreditRewards.UI.Controller;

[QueryProperty(nameof(Category), "Category")]
public partial class RewardsPage : ContentPage
{
    private Category? _category;
    public Category? Category
    {
        get => _category;
        set
        {
            _category = value;
            OnPropertyChanged();
            BindingContext = _category;
        }
    }

    public RewardsPage()
    {
        InitializeComponent();
    }
}
