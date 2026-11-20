namespace Moonlight.App.Services;

public sealed class ThemeService : IThemeService
{
	private const string DarkModePreferenceKey = "is-dark-mode";

	public bool IsDarkMode => Preferences.Default.Get(DarkModePreferenceKey, false);

	public void SetDarkMode(bool isDarkMode)
	{
		Preferences.Default.Set(DarkModePreferenceKey, isDarkMode);

		if (Application.Current is not { } application)
		{
			throw new InvalidOperationException("The application is not available to apply the selected theme.");
		}

		application.UserAppTheme = isDarkMode ? AppTheme.Dark : AppTheme.Light;
	}
}
