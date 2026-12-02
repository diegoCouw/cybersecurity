namespace CyberAcademy.Application.Gamification;

/// <summary>
/// Streaks count consecutive weeks (Monday-Sunday) with at least one activity. You study about 5 hours
/// a week, so a daily streak would punish you. A week without activity yet does not break the streak
/// until that week is over.
/// </summary>
public static class StreakCalculator
{
    public static DateOnly WeekStart(DateOnly date) => date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

    public static int CurrentWeeklyStreak(IEnumerable<DateOnly> activityDates, DateOnly today)
    {
        var weeks = activityDates.Select(WeekStart).ToHashSet();
        var week = WeekStart(today);
        if (!weeks.Contains(week))
            week = week.AddDays(-7);

        var streak = 0;
        while (weeks.Contains(week))
        {
            streak++;
            week = week.AddDays(-7);
        }
        return streak;
    }
}
