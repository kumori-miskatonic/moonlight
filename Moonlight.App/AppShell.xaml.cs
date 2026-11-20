namespace Moonlight.App;

public partial class AppShell : Shell
{
	public AppShell(Views.RemindersView remindersView)
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(Views.SettingsView), typeof(Views.SettingsView));
		Items.Add(new ShellContent
		{
			Title = "Reminders",
			Route = "Reminders",
			Content = remindersView
		});
	}
}
