using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        for (int i = 0; i < 5; i++) // Configure thread count here
        {
            new Thread(HeavyWork).Start();
        }
    }
    static void HeavyWork()
    {
        Stopwatch sw = Stopwatch.StartNew();
        sw.Start();
        long sum = 0;
        for (long i = 0; i < uint.MaxValue; i++)
        {
            sum += i;
        }
        sw.Stop();
        Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} Finished Time {sw.ElapsedMilliseconds} ms");
    }
}
