using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Interfaces
{
    interface ILogger
    {
        void Log(string message);

        // Default implementation (C# 8+)
        void DefaultLog()
        {
            Console.WriteLine("This is a default log message.");
        }
    }

    class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Log: " + message);
        }
    }

    class InterfaceDefaultMethodDemo
    {
        static void Main()
        {
            ConsoleLogger logger = new ConsoleLogger();
            logger.Log("Hello");

            // Fix: Call DefaultLog via interface reference
            ILogger iLogger = logger;
            iLogger.DefaultLog();
        }
    }
}
