using CreditRewards.UI.Helpers;

namespace CreditRewards.UI.Controller;

public partial class DashboardPage : ContentPage
{
    private readonly ResponsiveHelper _responsive = new();

    public DashboardPage()
    {
        try
        {
            InitializeComponent();
            BindingContext = _responsive;
        }
        catch (Exception ex)
        {
            var path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "error.txt");
            System.IO.File.WriteAllText(path, ex.ToString());
            Console.WriteLine("DASHBOARD XAML ERROR: " + ex.ToString());
            throw;
        }
    }

    public System.Collections.ObjectModel.ObservableCollection<Model.Card> UserCards => App.UserCards;
    public System.Collections.ObjectModel.ObservableCollection<Model.Category> Categories => App.Categories;

    public System.Collections.ObjectModel.ObservableCollection<Model.AllCards> AvailableBankData { get; } = new();
    public System.Collections.ObjectModel.ObservableCollection<string> AvailableBanks { get; } = new();
    public System.Collections.ObjectModel.ObservableCollection<string> AvailableCards { get; } = new();
    public System.Collections.ObjectModel.ObservableCollection<string> SearchSuggestions { get; } = new();
    
    private List<string> _allSearchableCards = new();

    private string _greeting = "Hi, User";
    public string Greeting
    {
        get => _greeting;
        set
        {
            _greeting = value;
            OnPropertyChanged();
        }
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        var userJson = Preferences.Get("CurrentUser", string.Empty);
        if (!string.IsNullOrEmpty(userJson))
        {
            var user = System.Text.Json.JsonSerializer.Deserialize<Model.UserData>(userJson);
            if (user != null)
                Greeting = $"Hi, {user.Name}";
        }
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        _responsive.Update(width, height);
    }

    private async Task<bool> GetAllCards()
    {
        AvailableBankData.Clear();
        AvailableBankData.Add(new Model.AllCards("HDFC Bank", new List<string> { "Swiggy Card", "Pixel Card", "Rupay Card", "VISA Card", "Moneyback Card", "Regalia Gold Card", "Diners Club Black Card" }));
        AvailableBankData.Add(new Model.AllCards("ICICI Bank", new List<string> { "Amazon Card", "Gold Card"}));
        AvailableBankData.Add(new Model.AllCards("Yes Bank", new List<string> { "Select Card", "Rupay Card" }));
        
        AvailableBanks.Clear();
        _allSearchableCards.Clear();
        foreach (var data in AvailableBankData)
        {
            AvailableBanks.Add(data.Bank);
            foreach (var card in data.Cards)
            {
                if (!string.IsNullOrWhiteSpace(card))
                {
                    _allSearchableCards.Add($"{data.Bank} {card}");
                }
            }
        }
        
        return true;
    }

    private async void OnAddNewCardClicked(object sender, EventArgs e)
    {
        await GetAllCards();
        _selectedBankIndex = -1;
        _selectedCardIndex = -1;
        BankLabel.Text = "Bank";
        BankLabel.TextColor = (Color)App.Current!.Resources["TextSubtle"]!;
        CardLabel.Text = "Card";
        CardLabel.TextColor = (Color)App.Current!.Resources["TextSubtle"]!;
        LimitEntry.Text = string.Empty;
        CardSearchEntry.Text = string.Empty;
        SearchSuggestions.Clear();
        CardSearchSuggestionsList.ItemsSource = SearchSuggestions;
        UpdateConfirmButtonState();
        AddCardOverlay.IsVisible = true;
    }

    private int _selectingFor = 0; // 0 = Bank, 1 = Card
    private int _selectedBankIndex = -1;
    private int _selectedCardIndex = -1;


    private void OnBankPickerTapped(object sender, EventArgs e)
    {
        _selectingFor = 0;
        SelectionTitle.Text = "Select Bank";
        SelectionList.ItemsSource = AvailableBanks;
        SelectionOverlay.IsVisible = true;
    }

    private void OnCardPickerTapped(object sender, EventArgs e)
    {
        if (_selectedBankIndex < 0) return; // Must select bank first
        _selectingFor = 1;
        SelectionTitle.Text = "Select Card";
        SelectionList.ItemsSource = AvailableCards;
        SelectionOverlay.IsVisible = true;
    }

    private void OnCancelSelectionClicked(object sender, EventArgs e)
    {
        SelectionList.SelectedItem = null;
        SelectionOverlay.IsVisible = false;
    }

    private void OnSelectionListChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection.FirstOrDefault() as string;
        if (selected == null) return;

        if (_selectingFor == 0)
        {
            int index = AvailableBanks.IndexOf(selected);
            if (index >= 0)
            {
                _selectedBankIndex = index;
                BankLabel.Text = selected;
                BankLabel.TextColor = (Color)App.Current!.Resources["TextPrimary"]!;
                
                AvailableCards.Clear();
                var selectedBank = AvailableBankData[index];
                foreach (var card in selectedBank.Cards)
                {
                    AvailableCards.Add(card);
                }
                
                _selectedCardIndex = -1;
                CardLabel.Text = "Card";
                CardLabel.TextColor = (Color)App.Current!.Resources["TextSubtle"]!;
            }
        }
        else
        {
            int index = AvailableCards.IndexOf(selected);
            if (index >= 0)
            {
                _selectedCardIndex = index;
                CardLabel.Text = selected;
                CardLabel.TextColor = (Color)App.Current!.Resources["TextPrimary"]!;
            }
        }

        UpdateConfirmButtonState();
        SelectionList.SelectedItem = null;
        SelectionOverlay.IsVisible = false;
    }

    private void UpdateConfirmButtonState()
    {
        bool isValid = _selectedBankIndex >= 0 && _selectedCardIndex >= 0;
        ConfirmAddCardBtn.IsEnabled = isValid;
        ConfirmAddCardBtn.Background = isValid 
            ? (Brush)App.Current!.Resources["BrandGradient"]! 
            : new SolidColorBrush((Color)App.Current!.Resources["SurfaceSecondary"]!);
    }

    private void OnCancelAddCardClicked(object sender, EventArgs e)
    {
        AddCardOverlay.IsVisible = false;
        _selectedBankIndex = -1;
        _selectedCardIndex = -1;
        BankLabel.Text = "Bank";
        BankLabel.TextColor = (Color)App.Current!.Resources["TextSubtle"]!;
        CardLabel.Text = "Card";
        CardLabel.TextColor = (Color)App.Current!.Resources["TextSubtle"]!;
        LimitEntry.Text = string.Empty;
        CardSearchEntry.Text = string.Empty;
        SearchSuggestions.Clear();
        SearchSuggestionsContainer.IsVisible = false;
        UpdateConfirmButtonState();
    }

    private async void OnConfirmAddCardClicked(object sender, EventArgs e)
    {
        if (_selectedBankIndex >= 0 && _selectedCardIndex >= 0)
        {
            var bank = AvailableBanks[_selectedBankIndex];
            var cardName = AvailableCards[_selectedCardIndex];

            if (System.Linq.Enumerable.Any(App.UserCards, c => c.Bank == bank && c.CardName == cardName))
            {
                await DisplayAlertAsync("Card Already Added", $"You have already added the {cardName} from {bank} to your dashboard.", "OK");
                return;
            }

            int? limit = null;
            if (int.TryParse(LimitEntry.Text, out int parsedLimit))
            {
                limit = parsedLimit;
            }
            
            App.UserCards.Add(new Model.Card(bank, cardName, limit: limit, isShown: false));
            SaveUserCards();
        }
        AddCardOverlay.IsVisible = false;
        SearchSuggestionsContainer.IsVisible = false;
        CardSearchEntry.Text = string.Empty;
    }

    private async void OnCategoryTapped(object sender, EventArgs e)
    {
        if (sender is View view && view.BindingContext is Model.Category category)
        {
            var parameters = new Dictionary<string, object>
            {
                { "Category", category }
            };
            await Shell.Current.GoToAsync("RewardsPage", parameters);
        }
    }
    
    private bool _isSelectingSuggestion = false;

    private void OnCardSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSelectingSuggestion) return;
        
        SearchSuggestions.Clear();
        var query = e.NewTextValue?.ToLowerInvariant();
        
        if (string.IsNullOrWhiteSpace(query))
        {
            return;
        }

        var matches = _allSearchableCards.Where(c => c.ToLowerInvariant().Contains(query)).ToList();
        
        foreach (var match in matches)
        {
            SearchSuggestions.Add(match);
        }

        SearchSuggestionsContainer.IsVisible = SearchSuggestions.Count > 0;
    }

    private void OnCardSearchIconClicked(object sender, EventArgs e)
    {
        OnCardSearchButtonPressed(sender, e);
    }

    private void OnClearSearchClicked(object sender, EventArgs e)
    {
        CardSearchEntry.Text = string.Empty;
        SearchSuggestions.Clear();
        SearchSuggestionsContainer.IsVisible = false;
    }

    private void OnCardSuggestionSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is string selected)
        {
            SelectCardSuggestion(selected);
        }
    }

    private void SelectCardSuggestion(string selected)
    {
        // Find the matching bank and card
        for (int i = 0; i < AvailableBankData.Count; i++)
        {
            var bankData = AvailableBankData[i];
            for (int j = 0; j < bankData.Cards.Count; j++)
            {
                var card = bankData.Cards[j];
                if ($"{bankData.Bank} {card}" == selected)
                {
                    _selectedBankIndex = i;
                    BankLabel.Text = bankData.Bank;
                    BankLabel.TextColor = (Color)App.Current!.Resources["TextPrimary"]!;

                    AvailableCards.Clear();
                    foreach (var c in bankData.Cards) AvailableCards.Add(c);

                    _selectedCardIndex = j;
                    CardLabel.Text = card;
                    CardLabel.TextColor = (Color)App.Current!.Resources["TextPrimary"]!;
                    
                    UpdateConfirmButtonState();
                    
                    _isSelectingSuggestion = true;
                    CardSearchEntry.Text = selected;
                    _isSelectingSuggestion = false;
                    
                    SearchSuggestions.Clear();
                    SearchSuggestionsContainer.IsVisible = false;
                    CardSearchSuggestionsList.SelectedItem = null;
                    return;
                }
            }
        }
    }

    private async void OnCardSearchButtonPressed(object sender, EventArgs e)
    {
        var query = CardSearchEntry.Text;
        if (string.IsNullOrWhiteSpace(query)) return;
        
        // If they pressed enter and there's exactly 1 match, auto-select it
        if (SearchSuggestions.Count == 1)
        {
            SelectCardSuggestion(SearchSuggestions[0]);
            return;
        }
        
        // If the card isn't in suggestions or they pressed enter with a non-matching query
        var exactMatch = _allSearchableCards.FirstOrDefault(c => string.Equals(c, query, StringComparison.OrdinalIgnoreCase));
        if (exactMatch == null)
        {
            bool found = await searchCard(query);
            if (found)
            {
                await GetAllCards();
                // trigger search logic again?
            }
            else
            {
                await DisplayAlertAsync("Card Not Found", "Sorry we are unable to find your card", "OK");
            }
        }
    }

    private Task<bool> searchCard(string card)
    {
        // Placeholder for future API implementation
        return Task.FromResult(false);
    }

    private void OnToggleLimitClicked(object sender, EventArgs e)
    {
        if (sender is View view && view.BindingContext is Model.Card card)
        {
            card.IsShown = !card.IsShown;
            SaveUserCards();
        }
    }

    private void OnDeleteCardClicked(object sender, EventArgs e)
    {
        if (sender is View view && view.BindingContext is Model.Card card)
        {
            App.UserCards.Remove(card);
            SaveUserCards();
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        Preferences.Remove("CurrentUser");
        Preferences.Remove("SavedUserCards");
        App.UserCards.Clear();
        App.Categories.Clear();
        await Shell.Current.GoToAsync("//LoginPage");
    }

    private void SaveUserCards()
    {
        var cardsJson = System.Text.Json.JsonSerializer.Serialize(App.UserCards);
        Preferences.Set("SavedUserCards", cardsJson);
    }
}

public class BoolToEyeIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is bool isShown)
            return isShown ? Helpers.IconFont.VisibilityOff : Helpers.IconFont.Visibility;
        return Helpers.IconFont.Visibility;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class NullToBoolConverter : IValueConverter
{
    public bool Invert { get; set; } = false;
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        return Invert ? value != null : value == null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class LimitTextConverter : IMultiValueConverter
{
    public object? Convert(object[]? values, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (values != null && values.Length == 2)
        {
            var limit = values[0] as int?;
            var isShown = values[1] is bool b ? b : false;
            
            if (limit == null) return "Limit: -";
            if (!isShown) return "Limit: XX,XXX INR";
            return $"Limit: {limit:N0} INR";
        }
        return "Limit: -";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class ColorToGradientConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        Color baseColor = Color.FromArgb("#7C3AED"); // Default AccentPurple
        if (value is string hex && !string.IsNullOrWhiteSpace(hex))
        {
            try { baseColor = Color.FromArgb(hex); } catch { }
        }
        else if (value is Color c)
        {
            baseColor = c;
        }
        return new LinearGradientBrush(
            new GradientStopCollection
            {
                new GradientStop(baseColor, 0.0f),
                new GradientStop(baseColor.WithLuminosity(Math.Max(0, baseColor.GetLuminosity() - 0.15f)), 1.0f)
            },
            new Point(0, 0),
            new Point(1, 1)
        );
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class ColorToSolidBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        Color baseColor = Color.FromArgb("#7C3AED"); // Default AccentPurple
        if (value is string hex && !string.IsNullOrWhiteSpace(hex))
        {
            try { baseColor = Color.FromArgb(hex); } catch { }
        }
        else if (value is Color c)
        {
            baseColor = c;
        }
        return new SolidColorBrush(baseColor);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
