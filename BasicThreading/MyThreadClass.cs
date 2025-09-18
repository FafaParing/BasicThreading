using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BasicThreading
{
    internal class MyThreadClass
    {
        public static void Thread1()
        {
            for (int i = 0; i < 6; i++)

            {
                Thread thread = Thread.CurrentThread;
                Console.WriteLine("Name of thread: " + thread.Name + " = " + i);
                Thread.Sleep(1500);

            }
        }
    }
}
