using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Moonlight.App.Data;
using Moonlight.App.Models;
using SQLite;

namespace Moonlight.App.ViewModels;

public sealed partial class CalendarViewModel : ObservableObject
{
	private readonly SQLiteDatabase _database;
	private readonly ILogger<CalendarViewModel> _logger;
	private List<Reminder> _reminders = [];

	public CalendarViewModel(SQLiteDatabase database, ILogger<CalendarViewModel> logger)
	{
		_database = database;
		_logger = logger;
		RefreshCalendar();
	}

	[ObservableProperty]
	private ObservableCollection<CalendarDay> _days = [];

	[ObservableProperty]
	private ObservableCollection<Reminder> _selectedDayReminders = [];

	[ObservableProperty]
	private DateTime _selectedDate = DateTime.Today;

	[ObservableProperty]
	private string _monthTitle = string.Empty;

	[ObservableProperty]
	private string _selectedDateTitle = string.Empty;

	[ObservableProperty]
	private string _statusMessage = string.Empty;

	[ObservableProperty]
	private bool _isBusy;

	[RelayCommand]
	private async Task LoadCalendarAsync()
	{
		if (IsBusy)
		{
			return;
		}

		try
		{
			IsBusy = true;
			StatusMessage = string.Empty;
			_reminders = await _database.GetRemindersAsync();
			RefreshCalendar();
		}
		catch (SQLiteException exception)
		{
			_logger.LogError(exception, "Could not load reminders for the calendar.");
			StatusMessage = "Your calendar reminders could not be loaded. Please try again.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private void PreviousMonth() => SelectedDate = SelectedDate.AddMonths(-1);

	[RelayCommand]
	private void NextMonth() => SelectedDate = SelectedDate.AddMonths(1);

	[RelayCommand]
	private void SelectDate(DateTime date) => SelectedDate = date;

	partial void OnSelectedDateChanged(DateTime value) => RefreshCalendar();

	private void RefreshCalendar()
	{
		var culture = CultureInfo.CurrentCulture;
		var monthStart = new DateTime(SelectedDate.Year, SelectedDate.Month, 1);
		var leadingDays = (7 + (int)monthStart.DayOfWeek - (int)culture.DateTimeFormat.FirstDayOfWeek) % 7;
		var firstVisibleDate = monthStart.AddDays(-leadingDays);

		MonthTitle = SelectedDate.ToString("MMMM yyyy", culture);
		SelectedDateTitle = SelectedDate.ToString("dddd, MMMM d", culture);
		Days = new ObservableCollection<CalendarDay>(
			Enumerable.Range(0, 42).Select(offset =>
			{
				var date = firstVisibleDate.AddDays(offset);
				return new CalendarDay(
					date,
					date.Month == SelectedDate.Month,
					date.Date == SelectedDate.Date,
					_reminders.Any(reminder => reminder.Due.Date == date.Date && !reminder.IsCompleted));
			}));
		SelectedDayReminders = new ObservableCollection<Reminder>(
			_reminders
				.Where(reminder => reminder.Due.Date == SelectedDate.Date)
				.OrderBy(reminder => reminder.Due));
	}
}
