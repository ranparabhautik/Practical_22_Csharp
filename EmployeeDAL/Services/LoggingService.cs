namespace EmployeeDAL.Services
{
    public sealed class LoggingService
    {
        private static LoggingService instance;
        private static readonly object lockobj = new object();
        private LoggingService()
        {
            Console.WriteLine("Logging service object created");
        }

        public static LoggingService GetInstance()
        {
            lock (lockobj)
            {
                if(instance == null)
                {
                    instance = new LoggingService();
                }
                return instance;
            }
        }

        public void Log(string msg)
        {
            File.AppendAllText("log.txt",$"{DateTime.Now}  {msg}\n");
        }
    }
}
