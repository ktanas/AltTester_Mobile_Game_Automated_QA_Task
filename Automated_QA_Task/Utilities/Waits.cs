
namespace Automated_QA_Task.Utilities
{
    public static class Waits
    {
        public static bool FluentWaitUntilListIsTruncated<T>(List<T> list, int previousListRecordCount, int timeLimit, double interval)
        {
            DateTime startTime = DateTime.Now;

            while (list.Count >= previousListRecordCount)
            {
                TimeSpan elapsedTime = DateTime.Now - startTime;
                if (elapsedTime.TotalSeconds > timeLimit)
                    return false;

                // It is assumed that time limit and interval are specified in seconds
                Thread.Sleep((int)interval * 1000);
            }
            return true;
        }

    }
}
