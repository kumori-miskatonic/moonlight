using CommunityToolkit.Mvvm.ComponentModel;
using Moonlight.App.Services;

namespace Moonlight.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
	private readonly IThemeService _themeService;

	public SettingsViewModel(IThemeService themeService)
	{
		_themeService = themeService;
		_isDarkMode = themeService.IsDarkMode;
	}

	[ObservableProperty]
	private bool _isDarkMode;

	partial void OnIsDarkModeChanged(bool value)
	{
		_themeService.SetDarkMode(value);
	}
}
