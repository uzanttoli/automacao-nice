namespace PyxisNice.Utils
{
    public static class IntervalCalculator
    {
        public static DateTime GetCurrentInterval(DateTime currentTime, int intervalMinutes = 15)
        {
            var intervalTime = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day, currentTime.Hour, (currentTime.Minute / intervalMinutes) * intervalMinutes, 0);
            return intervalTime;
        }
    }
}
