using Microsoft.Extensions.DependencyInjection;

namespace CreditRewards.UI;

public partial class App : Application
{
	public static System.Collections.ObjectModel.ObservableCollection<Model.Card> UserCards { get; set; } = new();
	public static System.Collections.ObjectModel.ObservableCollection<Model.Category> Categories { get; set; } = new();

	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}