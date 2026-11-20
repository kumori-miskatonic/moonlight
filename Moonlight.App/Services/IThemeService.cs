namespace Moonlight.App.Services;

public interface IThemeService
{
	bool IsDarkMode { get; }

	void SetDarkMode(bool isDarkMode);
}
