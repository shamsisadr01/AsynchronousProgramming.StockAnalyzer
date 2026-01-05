using System.Diagnostics;

namespace StockAnalyzer.AdvancedTopics
{
    internal class Program
    {
        private static Random random = new();
        private static object snycRoot = new();

        private static object lock1 = new();
        private static object lock2 = new();

        private static ThreadLocal<decimal> threadLocal = new();
        private static AsyncLocal<decimal> asycnLocal = new();
        static async Task Main(string[] args)
        {
            Stopwatch stopwatch = new();
            stopwatch.Start();


            var result = Enumerable.Range(0, 100).AsParallel().AsOrdered().Select(Compute)
                .Take(10);

            result.ForAll(Console.WriteLine);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            //var total = 0;
            //asycnLocal.Value = 200;
            //ParallelOptions parallelOptions = new ParallelOptions();
            //parallelOptions.MaxDegreeOfParallelism = 1;

            //Parallel.For(0, 100, parallelOptions, (i) =>
            //{
            //    var currentValue = asycnLocal.Value;
            //    asycnLocal.Value = Compute(i);
            //});

            //Console.WriteLine(asycnLocal.Value);

            //for (int i = 0; i < 100; i++)
            //{
            //    total += Compute(i);
            //}

            //Parallel.For(0, 100, (i) =>
            //{
            //    var result = Compute(i);
            //    Interlocked.Add(ref total, (int)result);
            //    //lock (snycRoot)
            //    //{
            //    //    total += result;
            //    //}

            //});

            //CancellationTokenSource cancellationTokenSource = new();
            //cancellationTokenSource.CancelAfter(50);

            //ParallelOptions parallelOptions = new ParallelOptions();
            //parallelOptions.CancellationToken = cancellationTokenSource.Token;
            //parallelOptions.MaxDegreeOfParallelism = 1;

            //Parallel.For(0, 100, parallelOptions, (i) =>
            //{
            //    var result = (int)Compute(i);
            //    Interlocked.Add(ref total, result);
            //});

            //var t1 = Task.Run(() =>
            //{
            //    lock (lock1)
            //    {
            //        Thread.Sleep(1);

            //        lock (lock2)
            //        {
            //            Console.WriteLine("ok");
            //        }
            //    }
            //});

            //var t2 = Task.Run(() =>
            //{
            //    lock (lock2)
            //    {
            //        Thread.Sleep(1);

            //        lock (lock1)
            //        {
            //            Console.WriteLine("ok");
            //        }
            //    }
            //});

            //await Task.WhenAll(t1, t2);

            stopwatch.Stop();
            //Console.WriteLine(total);
            Console.WriteLine($"Time : {stopwatch.ElapsedMilliseconds}");
            Console.ReadLine();
        }

        static decimal Compute(int value)
        {
            var randomMilliseconds = random.Next(10, 50);
            var end = DateTime.Now + TimeSpan.FromMilliseconds(randomMilliseconds);

            while (DateTime.Now < end) ;

            return value + 0.5m;
        }
    }
}
