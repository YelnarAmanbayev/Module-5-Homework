using System;
using System.Threading.Tasks;

namespace Module_5_Singleton
{
    class Program
    {
        static void Main(string[] args)
        {
            ConfigurationManager a = ConfigurationManager.GetInstance();
            ConfigurationManager b = ConfigurationManager.GetInstance();

            Console.WriteLine("Один экземпляр: " + Object.ReferenceEquals(a, b));

            a.SetSetting("Theme", "Dark");
            Console.WriteLine("Theme: " + b.GetSetting("Theme"));

            string path = "settings.txt";
            a.SaveToFile(path);

            Task[] tasks = new Task[5];

            for (int i = 0; i < 5; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    ConfigurationManager cfg = ConfigurationManager.GetInstance();
                    cfg.SetSetting("Thread", "ID: " + System.Threading.Thread.CurrentThread.ManagedThreadId);
                });
            }

            Task.WaitAll(tasks);

            Console.WriteLine("Thread setting: " +
                ConfigurationManager.GetInstance().GetSetting("Thread"));
        }
    }
}