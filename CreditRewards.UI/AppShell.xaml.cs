namespace CreditRewards.UI;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("AddCardsPage", typeof(Controller.AddCardsPage));
		Routing.RegisterRoute("RewardsPage", typeof(Controller.RewardsPage));
	}
}
