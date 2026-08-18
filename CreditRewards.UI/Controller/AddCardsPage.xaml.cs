using CreditRewards.UI.Helpers;

namespace CreditRewards.UI.Controller;

public partial class AddCardsPage : ContentPage
{
    private readonly ResponsiveHelper _responsive = new();

    public AddCardsPage()
    {
        InitializeComponent();
        BindingContext = _responsive;
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        _responsive.Update(width, height);
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    private async void OnAddCardClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
