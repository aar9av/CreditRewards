using System.ComponentModel;
using Microsoft.Maui.Graphics;

namespace CreditRewards.UI.Model;

public class Card : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    private string _bank = string.Empty;
    private string _cardName = string.Empty;

    public string Bank
    {
        get => _bank;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Bank name cannot be blank.");
            _bank = value;
        }
    }

    public string CardName
    {
        get => _cardName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Card name cannot be blank.");
            _cardName = value;
        }
    }

    public int? Limit { get; set; }

    private bool isShown = false;
    public bool IsShown 
    { 
        get => isShown; 
        set 
        { 
            isShown = value; 
            OnPropertyChanged(nameof(IsShown)); 
        } 
    }

    public ImageSource? BankLogo { get; set; }
    public string? CardThemeHex { get; set; }

    public Card(string bank, string cardName, int? limit = null, ImageSource? bankLogo = null, string? cardThemeHex = null, bool isShown = false)
    {
        Bank = bank;
        CardName = cardName;
        Limit = limit;
        BankLogo = bankLogo;
        CardThemeHex = cardThemeHex;
        IsShown = isShown;
    }
}
