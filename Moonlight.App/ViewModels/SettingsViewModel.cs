using CommunityToolkit.Mvvm.ComponentModel;
using Moonlight.App.Services;

namespace Moonlight.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
	private readonly IThemeService _themeService;
	private readonly FontSizeService _fontSizeService;

	public SettingsViewModel(IThemeService themeService, FontSizeService fontSizeService)
	{
		_themeService = themeService;
		_fontSizeService = fontSizeService;
		_isDarkMode = themeService.IsDarkMode;
		_fontScale = fontSizeService.Scale;
	}

	[ObservableProperty]
	private bool _isDarkMode;

	[ObservableProperty]
	private double _fontScale;

	partial void OnIsDarkModeChanged(bool value)
	{
		_themeService.SetDarkMode(value);
	}

	partial void OnFontScaleChanged(double value)
	{
		_fontSizeService.SetScale(value);
	}
}
