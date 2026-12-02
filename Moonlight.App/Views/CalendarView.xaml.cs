using Moonlight.App.Models;
using Moonlight.App.ViewModels;

namespace Moonlight.App.Views;

public partial class CalendarView : ContentView
{
	private readonly CalendarViewModel _viewModel;

	public CalendarView(CalendarViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = viewModel;
	}

	public Task LoadCalendarAsync() => _viewModel.LoadCalendarCommand.ExecuteAsync(null);

	private void OnCalendarDayClicked(object? sender, EventArgs e)
	{
		if (sender is Button { BindingContext: CalendarDay day })
		{
			_viewModel.SelectDateCommand.Execute(day.Date);
		}
	}
}
