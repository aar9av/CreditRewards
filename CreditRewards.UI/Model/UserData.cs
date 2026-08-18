namespace CreditRewards.UI.Model;

public class UserData
{
    private string name = string.Empty;
    private string email = string.Empty;

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be blank.");
            name = value;
        }
    }

    public string Email
    {
        get => email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Invalid email address. It must contain '@'.");
            email = value;
        }
    }

    public string? LoginToken { get; set; }
    public string? RefreshToken { get; set; }

    public UserData(string name, string email, string? loginToken = null, string? refreshToken = null)
    {
        Name = name;
        Email = email;
        LoginToken = loginToken;
        RefreshToken = refreshToken;
    }
}
