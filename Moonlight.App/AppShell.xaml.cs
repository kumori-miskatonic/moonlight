namespace Moonlight.App;

public partial class AppShell : Shell
{
	public AppShell(MainPage mainPage)
	{
		InitializeComponent();

		FlyoutBehavior = FlyoutBehavior.Disabled;
		Shell.SetNavBarIsVisible(mainPage, false);
		Items.Add(new ShellContent
		{
			Content = mainPage
		});
	}
}
