using Microsoft.Extensions.DependencyInjection;

namespace Moonlight.App;

public partial class App : Application
{
	private readonly IServiceProvider _services;

	public App(
		IServiceProvider services,
		Services.IThemeService themeService,
		Services.FontSizeService fontSizeService)
	{
		InitializeComponent();
		_services = services;
		UserAppTheme = themeService.IsDarkMode ? AppTheme.Dark : AppTheme.Light;
		fontSizeService.Apply(Resources);
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(_services.GetRequiredService<AppShell>());
	}
}