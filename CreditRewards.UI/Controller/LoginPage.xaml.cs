using CreditRewards.UI.Helpers;

namespace CreditRewards.UI.Controller;

public partial class LoginPage : ContentPage
{
    private readonly ResponsiveHelper _responsive = new();

    public LoginPage()
    {
        try
        {
            InitializeComponent();
            BindingContext = _responsive;
        }
        catch (Exception ex)
        {
            var path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "error_login.txt");
            System.IO.File.WriteAllText(path, ex.ToString());
            Console.WriteLine("LOGIN XAML ERROR: " + ex.ToString());
            throw;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var userJson = Preferences.Get("CurrentUser", string.Empty);
        if (!string.IsNullOrEmpty(userJson))
        {
            var user = System.Text.Json.JsonSerializer.Deserialize<Model.UserData>(userJson);
            if (user != null)
            {
                await GetUserCards(user.Email);
                await GetCategories();
            }

            Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(100), async () =>
            {
                await Shell.Current.GoToAsync("//DashboardPage");
            });
        }
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        _responsive.Update(width, height);
    }

    private async void OnGoogleLoginClicked(object sender, EventArgs e)
    {
        try
        {
            if (!await Authenticate())
                throw new Exception("Authentication failed");

            if (!await GetUserCards("aar9av@gmail.com"))
                throw new Exception("Failed to get user cards");

            if (!await GetCategories())
                throw new Exception("Failed to get categories");

            await Shell.Current.GoToAsync("//DashboardPage");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Login Error", ex.Message, "OK");
        }
    }

    private async Task<bool> Authenticate()
    {
        await Task.Delay(200); // Simulate network call
        var user = new Model.UserData("Arnav Gupta", "aar9av@gmail.com", "token", "refreshToken");
        var userJson = System.Text.Json.JsonSerializer.Serialize(user);
        Preferences.Set("CurrentUser", userJson);
        return true;
    }

    private async Task<bool> GetUserCards(string email)
    {
        await Task.Delay(200); // Simulate network call
        App.UserCards.Clear();
        var savedJson = Preferences.Get("SavedUserCards", string.Empty);
        if (!string.IsNullOrEmpty(savedJson))
        {
            var saved = System.Text.Json.JsonSerializer.Deserialize<List<Model.Card>>(savedJson);
            if (saved != null)
            {
                foreach (var card in saved) App.UserCards.Add(card);
                return true;
            }
        }
        App.UserCards.Add(new Model.Card("HDFC Bank", "Swiggy Card", 190000, cardThemeHex: "#F97316"));
        App.UserCards.Add(new Model.Card("Axis Bank", "Neo Card", 23000, cardThemeHex: "#7F1D1D"));
        App.UserCards.Add(new Model.Card("ICICI Bank", "Amazon Card", cardThemeHex: "#000000"));
        return true;
    }

    private async Task<bool> GetCategories()
    {
        await Task.Delay(200); // Simulate network call
        App.Categories.Clear();
        App.Categories.Add(new Model.Category("Amazon"));
        App.Categories.Add(new Model.Category("Flipkart"));
        App.Categories.Add(new Model.Category("Movie"));
        return true;
    }
}
