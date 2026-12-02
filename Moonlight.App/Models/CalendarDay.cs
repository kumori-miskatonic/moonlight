namespace Moonlight.App.Models;

public sealed record CalendarDay(DateTime Date, bool IsCurrentMonth, bool IsSelected, bool HasReminders)
{
	public string DayNumber => Date.Day.ToString();
}
