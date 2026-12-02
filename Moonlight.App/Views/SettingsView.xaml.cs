using Moonlight.App.ViewModels;

namespace Moonlight.App.Views;

public partial class SettingsView : ContentView
{
	public SettingsView(SettingsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
