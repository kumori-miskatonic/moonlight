namespace Moonlight.App;

public partial class MainPage : ContentPage
{
	private readonly Views.RemindersView _remindersView;
	private readonly Views.CalendarView _calendarView;
	private readonly Views.SettingsView _settingsView;
	private ContentView _currentView;
	private string _selectedTab = "Reminders";

	public MainPage(
		Views.RemindersView remindersView,
		Views.CalendarView calendarView,
		Views.SettingsView settingsView)
	{
		InitializeComponent();
		_remindersView = remindersView;
		_calendarView = calendarView;
		_settingsView = settingsView;
		_currentView = remindersView;
		PageHost.Content = _currentView;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await LoadCurrentViewAsync();
	}

	public string SelectedTab
	{
		get => _selectedTab;
		private set
		{
			if (_selectedTab == value)
			{
				return;
			}

			_selectedTab = value;
			OnPropertyChanged();
		}
	}

	private async void OnTabClicked(object? sender, EventArgs e)
	{
		if (sender is not Button { CommandParameter: string tabName })
		{
			return;
		}

		switch (tabName)
		{
			case "Reminders":
				_currentView = _remindersView;
				SelectedTab = tabName;
				break;
			case "Calendar":
				_currentView = _calendarView;
				SelectedTab = tabName;
				break;
			case "Settings":
				_currentView = _settingsView;
				SelectedTab = tabName;
				break;
			default:
				return;
		}

		PageHost.Content = _currentView;
		await LoadCurrentViewAsync();
	}

	private Task LoadCurrentViewAsync() => _currentView switch
	{
		Views.RemindersView => _remindersView.LoadRemindersAsync(),
		Views.CalendarView => _calendarView.LoadCalendarAsync(),
		_ => Task.CompletedTask
	};
}
