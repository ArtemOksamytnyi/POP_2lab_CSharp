using System;
using System.Threading;
using System.Text;

class Program
{
    private static readonly int dim = 1_000_000_000;
    private static readonly int threadNum = 12;

    private readonly Thread[] thread = new Thread[threadNum];

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Program main = new Program();
        main.InitArr();

        Console.WriteLine($"Масив ініціалізовано. Розмір: {dim}, Потоків: {threadNum}");
        Console.WriteLine();

        var result = main.ParallelMin(); 
        Console.WriteLine($"Мінімальний елемент: {result.minValue} (індекс: {result.minIndex})");
        Console.ReadKey();
    }

    private int threadCount = 0;
    private int globalMinValue = int.MaxValue;
    private int globalMinIndex = -1;

    private (int minValue, int minIndex) ParallelMin()
    {
        int partSize = dim / threadNum;

        for (int i = 0; i < threadNum; i++)
        {
            int startIndex = i * partSize;
            int finishIndex = (i == threadNum - 1) ? dim : (i + 1) * partSize;

            thread[i] = new Thread(StarterThread);
            thread[i].Start(new Bound(startIndex, finishIndex));
        }

        lock (lockerForCount)
        {
            while (threadCount < threadNum)
            {
                Monitor.Wait(lockerForCount);
            }
        }

        return (globalMinValue, globalMinIndex);
    }

    private readonly int[] arr = new int[dim];

    private void InitArr()
    {
        Random rand = new Random();
        for (int i = 0; i < dim; i++)
        {
            arr[i] = i;
        }

        int randomIndex = rand.Next(0, dim);
        arr[randomIndex] = -rand.Next(1000, 10000);
    }

    private readonly object lockerForMin = new object();
    private void StarterThread(object param)
    {
        if (param is Bound bound)
        {
            var localMin = PartMin(bound.StartIndex, bound.FinishIndex);

            lock (lockerForMin)
            {
                CollectMin(localMin);
            }
            IncThreadCount();
        }
    }

    private readonly object lockerForCount = new object();
    private void IncThreadCount()
    {
        lock (lockerForCount)
        {
            threadCount++;
            Monitor.Pulse(lockerForCount);
        }
    }

    public void CollectMin((int value, int index) localMin)
    {
        if (localMin.value < globalMinValue)
        {
            globalMinValue = localMin.value;
            globalMinIndex = localMin.index;
        }
    }

    public (int value, int index) PartMin(int startIndex, int finishIndex)
    {
        int minValue = int.MaxValue;
        int minIndex = startIndex;

        for (int i = startIndex; i < finishIndex; i++)
        {
            if (arr[i] < minValue)
            {
                minValue = arr[i];
                minIndex = i;
            }
        }
        return (minValue, minIndex);
    }
}
