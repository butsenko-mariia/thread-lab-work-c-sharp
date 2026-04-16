using System;
using System.Threading;
using System.Linq;

class Program
{
    //private const int timeDifferenceBetweenThreads = 5;
    private static Random random = new Random();
    private static ChildThread[] childThreads;

    static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of threads:");
        int threadsNum = int.Parse(Console.ReadLine());
        Console.WriteLine("Main thread started.");
        childThreads = new ChildThread[threadsNum];

        for (int i = 0; i < threadsNum; i++)
        {
            childThreads[i] = new ChildThread(i, random.Next(1, 10), random.Next(1, 20));
        }
        childThreads = childThreads.OrderBy(x => x.TimeSecondsWork).ToArray();  
        
        //foreach (var x in childThreads)
        //{
        //    Console.WriteLine($"Thread {x.Id} - time: {x.TimeSecondsWork} - step: {x.Step}" );
        //}

        Thread breakingThread = new Thread(StopTimer);
        breakingThread.Start();

        foreach (var childThread in childThreads)
        {
            childThread.Join();
        }

        Console.WriteLine("Main thread ended.");
    }

    static void StopTimer()
    {
        Thread.Sleep(1000 * (childThreads[0].TimeSecondsWork));
        childThreads[0].CanBreak = true;

        for (int i = 1; i < childThreads.Length; i++)
        {
            Thread.Sleep(1000 * (childThreads[i].TimeSecondsWork - childThreads[i - 1].TimeSecondsWork));
            childThreads[i].CanBreak = true;
        }
    }


}

class ChildThread
{
    private volatile bool canBreak = false;
    public int Step { get; }    
    public int TimeSecondsWork { get; }
    public bool CanBreak { get => canBreak; set => this.canBreak = value; }
    public int Id { get; }
    private Thread thread;

    public ChildThread(int id, int step, int timeSecondsWork)
    {
        this.Step = step;
        this.TimeSecondsWork = timeSecondsWork;
        this.Id = id;
        this.thread = new Thread(FindSum);
        this.thread.Start();
    }

    public void FindSum()
    {
        double sum = 0;
        long appendsNum = 0;

        Console.WriteLine($"Child thread {Id} started with time {TimeSecondsWork}.");

        while (!canBreak)
        {
            sum += Step;
            appendsNum++;
            //Thread.Sleep(1000);
            //Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} - sum: {sum}, appendsNum: {appendsNum}");
        }

        Console.WriteLine($"Child thread {Id} with step {Step} ended after {TimeSecondsWork} seconds. Sum: {sum}; appends: {appendsNum}.");
    }

    public void Join()
    {
        thread.Join();
    }
}