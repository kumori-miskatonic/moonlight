using Moonlight.App.Data;
using Moonlight.App.Models;
using Xunit;

namespace Moonlight.Tests.Data;

public sealed class SQLiteDatabaseTests
{
	[Fact]
	public async Task GetRemindersAsync_WhenDatabaseIsEmpty_ReturnsEmptyList()
	{
		await using var testDatabase = new TestDatabase();
		var database = testDatabase.Database;

		var reminders = await database.GetRemindersAsync();

		Assert.Empty(reminders);
	}

	[Fact]
	public async Task SaveReminderAsync_WhenInserting_AssignsIdAndPersistsReminder()
	{
		await using var testDatabase = new TestDatabase();
		var database = testDatabase.Database;
		var reminder = new Reminder
		{
			Text = "Review notes",
			Due = new DateTime(2026, 12, 4, 9, 30, 0),
			IsImportant = true
		};

		await database.SaveReminderAsync(reminder);

		var savedReminder = await database.GetReminderAsync(reminder.Id);
		Assert.True(reminder.Id > 0);
		Assert.NotNull(savedReminder);
		Assert.Equal(reminder.Text, savedReminder.Text);
		Assert.Equal(reminder.Due, savedReminder.Due);
		Assert.True(savedReminder.IsImportant);
	}

	[Fact]
	public async Task SaveReminderAsync_WhenUpdating_UpdatesExistingRecord()
	{
		await using var testDatabase = new TestDatabase();
		var database = testDatabase.Database;
		var reminder = new Reminder
		{
			Text = "Initial text",
			Due = new DateTime(2026, 12, 4, 9, 30, 0)
		};
		await database.SaveReminderAsync(reminder);
		var originalId = reminder.Id;

		reminder.Text = "Updated text";
		reminder.IsCompleted = true;
		await database.SaveReminderAsync(reminder);

		var reminders = await database.GetRemindersAsync();
		var savedReminder = await database.GetReminderAsync(originalId);
		Assert.Single(reminders);
		Assert.NotNull(savedReminder);
		Assert.Equal(originalId, savedReminder.Id);
		Assert.Equal("Updated text", savedReminder.Text);
		Assert.True(savedReminder.IsCompleted);
	}

	[Fact]
	public async Task GetRemindersAsync_OrdersIncompleteByDueBeforeCompleted()
	{
		await using var testDatabase = new TestDatabase();
		var database = testDatabase.Database;
		var completed = new Reminder
		{
			Text = "Completed",
			Due = new DateTime(2026, 12, 1),
			IsCompleted = true
		};
		var later = new Reminder
		{
			Text = "Later",
			Due = new DateTime(2026, 12, 3)
		};
		var earlier = new Reminder
		{
			Text = "Earlier",
			Due = new DateTime(2026, 12, 2)
		};

		await database.SaveReminderAsync(completed);
		await database.SaveReminderAsync(later);
		await database.SaveReminderAsync(earlier);

		var reminders = await database.GetRemindersAsync();

		Assert.Collection(
			reminders,
			reminder => Assert.Equal("Earlier", reminder.Text),
			reminder => Assert.Equal("Later", reminder.Text),
			reminder => Assert.Equal("Completed", reminder.Text));
	}

	[Fact]
	public async Task DeleteReminderAsync_RemovesReminder()
	{
		await using var testDatabase = new TestDatabase();
		var database = testDatabase.Database;
		var reminder = new Reminder
		{
			Text = "Remove me",
			Due = new DateTime(2026, 12, 4)
		};
		await database.SaveReminderAsync(reminder);

		await database.DeleteReminderAsync(reminder);

		Assert.Null(await database.GetReminderAsync(reminder.Id));
		Assert.Empty(await database.GetRemindersAsync());
	}

	private sealed class TestDatabase : IAsyncDisposable
	{
		private readonly string _path = Path.Combine(
			Path.GetTempPath(),
			$"moonlight-tests-{Guid.NewGuid():N}.db3");

		public TestDatabase()
		{
			Database = new SQLiteDatabase(_path);
		}

		public SQLiteDatabase Database { get; }

		public async ValueTask DisposeAsync()
		{
			await Database.DisposeAsync();
			File.Delete(_path);
		}
	}
}
