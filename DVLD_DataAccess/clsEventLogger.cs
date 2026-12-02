using System;
using System.Diagnostics;

namespace DVLD_DataAccess
{
    public static class clsEventLogger
    {
        private const string SourceName = "DVLD_APP";

        public static void LogError(Exception ex)
        {
            try
            {
                if (!EventLog.SourceExists(SourceName))
                    EventLog.CreateEventSource(SourceName, "Application");

                EventLog.WriteEntry(SourceName, ex.ToString(), EventLogEntryType.Error);
            }
            catch
            {

            }
        }
    }
}
