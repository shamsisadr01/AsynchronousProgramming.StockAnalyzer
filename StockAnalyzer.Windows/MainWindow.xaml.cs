using StockAnalyzer.Core;
using StockAnalyzer.Core.Domain;
using StockAnalyzer.Core.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;

namespace StockAnalyzer.Windows;

public partial class MainWindow : Window
{
    private static string API_URL = "https://ps-async.fekberg.com/api/stocks";
    private Stopwatch stopwatch = new Stopwatch();

    private CancellationTokenSource? cancellationTokenSource;
    private Random random = new Random();

    public MainWindow()
    {
        InitializeComponent();
    }



    private async void Search_Click(object sender, RoutedEventArgs e)
    {
        if (cancellationTokenSource is not null)
        {
            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
            cancellationTokenSource = null;

            Search.Content = "Search";

            return;
        }


        //var client = new WebClient();

        //var content = client.DownloadString($"{API_URL}/{StockIdentifier.Text}");

        //// Simulate that the web call takes a very long time
        //Thread.Sleep(10000);

        //using (var clinet = new HttpClient())
        //{
        //    var resTask = await clinet.GetAsync($"{API_URL}/{StockIdentifier.Text}");

        //    var res = await resTask.Content.ReadAsStringAsync();

        //    var data = JsonConvert.DeserializeObject<IEnumerable<StockPrice>>(res);

        //    Stocks.ItemsSource = data;
        //}
        try
        {
            // await GetStocks();

            cancellationTokenSource = new();

            cancellationTokenSource.Token.Register(() =>
            {
                Notes.Text = "Cancel Reuset";
            });

            Search.Content = "Cancel";

            BeforeLoadingStockData();


            //var identifier = StockIdentifier.Text.Split(',', ' ');
            //var data = new ObservableCollection<StockPrice>();
            //Stocks.ItemsSource = data;
            //var sockService = new StockDiskService();
            //var eunmrator = sockService.GetAllStockPrice();
            //await foreach (var price in eunmrator.WithCancellation(CancellationToken.None))
            //{
            //    if (identifier.Contains(price.Identifier))
            //    {
            //        data.Add(price);
            //    }
            //}


            //var progress = new Progress<IEnumerable<StockPrice>>();
            //progress.ProgressChanged += (_, stocks) =>
            //{
            //    StockProgress.Value += 1;
            //    Notes.Text += $"Loaded {stocks.Count()} for {stocks.First().Identifier}{Environment.NewLine}";
            //};
            //await SearchForStocks(progress);



            //var data = await SearchForStocks();
            //Stocks.ItemsSource = data.Where(price =>
            //    price.Identifier == StockIdentifier.Text);


            var stocks = new Dictionary<string, IEnumerable<StockPrice>>
            {
                { "MSFT", Generate("MSFT") },
                { "GOOGL", Generate("GOOGL") },
                { "AAPL", Generate("AAPL") },
                { "CAT", Generate("CAT") },
                { "ABC", Generate("ABC") },
                { "DEF", Generate("DEF") }
            };

            var bag = new ConcurrentBag<StockCalculation>();

            await Task.Run(() =>
            {
                try
                {
                    Parallel.ForEach(stocks, new ParallelOptions() { MaxDegreeOfParallelism = 2 },
                        (elemnet, state) =>
                    {
                        if (elemnet.Key == "ABC" || state.ShouldExitCurrentIteration)
                        {
                            state.Break();
                            return;
                        }

                        bag.Add(Calculate(elemnet.Value));
                    });
                }
                catch (Exception exception)
                {
                    throw;
                }

            });

            Stocks.ItemsSource = bag;


            //var data = await GetStockFor(StockIdentifier.Text);

            //Notes.Text = "Stock Loaded";
            //Stocks.ItemsSource = data;

            // await WhenAllWithWenAnyWithConcurentBag();


            //var sockService = new StockService();
            //await sockService.GetStockPricesFor(StockIdentifier.Text, cancellationTokenSource.Token);

            //var t1 = SearchForStocks(cancellationTokenSource.Token);

            //var t2 = t1.ContinueWith(t =>
            //{
            //    Dispatcher.Invoke(() =>
            //    {
            //        Notes.Text = t.Exception?.InnerException?.Message ?? string.Empty;
            //    });
            //}, TaskContinuationOptions.OnlyOnFaulted);

            //var t3 = t1.ContinueWith((task) =>
            //{
            //    var data = new List<StockPrice>();
            //    foreach (var line in task.Result.Skip(1))
            //    {
            //        var price = StockPrice.FromCSV(line);

            //        data.Add(price);
            //    }

            //    Dispatcher.Invoke(() =>
            //    {
            //        Stocks.ItemsSource = data.Where(sp => sp.Identifier == StockIdentifier.Text);
            //    });
            //}, TaskContinuationOptions.OnlyOnRanToCompletion);

            //t2.ContinueWith(_ =>
            //{
            //    Dispatcher.Invoke(() =>
            //    {
            //        AfterLoadingStockData();

            //        cancellationTokenSource.Dispose();
            //        cancellationTokenSource = null;

            //        Search.Content = "Search";
            //    });

            //});



        }
        catch (Exception exception)
        {
            Notes.Text = exception.Message;
        }

        AfterLoadingStockData();
    }


    private StockCalculation Calculate(IEnumerable<StockPrice> prices)
    {
        #region Start stopwatch
        var calculation = new StockCalculation();
        var watch = new Stopwatch();
        watch.Start();
        #endregion

        var end = DateTime.UtcNow.AddSeconds(4);

        // Spin a loop for a few seconds to simulate load
        while (DateTime.UtcNow < end)
        { }

        #region Return a result
        calculation.Identifier = prices.First().Identifier;
        calculation.Result = prices.Average(s => s.Open);

        watch.Stop();

        calculation.TotalSeconds = watch.Elapsed.Seconds;

        return calculation;
        #endregion
    }

    private IEnumerable<StockPrice> Generate(string stockIdentifier)
    {
        return Enumerable.Range(1, random.Next(10, 250))
            .Select(x => new StockPrice
            {
                Identifier = stockIdentifier,
                Open = random.Next(10, 1024)
            });
    }

    private Task<IEnumerable<StockPrice>> SearchForStocks()
    {
        var tcs = new TaskCompletionSource<IEnumerable<StockPrice>>();

        ThreadPool.QueueUserWorkItem(_ =>
        {
            var lines = File.ReadAllLines("StockPrices_Small.csv");
            var prices = new List<StockPrice>();

            foreach (var line in lines.Skip(1))
            {
                prices.Add(StockPrice.FromCSV(line));
            }

            tcs.SetResult(prices);
        });

        return tcs.Task;
    }

    private async Task SearchForStocks(
        IProgress<IEnumerable<StockPrice>> progress)
    {
        var service = new StockService();
        var loadingTasks = new List<Task<IEnumerable<StockPrice>>>();

        foreach (var identifier in StockIdentifier.Text.Split(' ', ','))
        {
            var loadTask = service.GetStockPricesFor(identifier,
                CancellationToken.None);

            loadTask = loadTask.ContinueWith(completedTask =>
            {
                progress?.Report(completedTask.Result);
                return completedTask.Result;
            });

            loadingTasks.Add(loadTask);
        }

        var data = await Task.WhenAll(loadingTasks);

        Stocks.ItemsSource = data.SelectMany(stock => stock);
    }

    private async Task<IEnumerable<StockPrice>> GetStockFor(string identifier)
    {
        var sockService = new StockService();
        var result = await sockService.GetStockPricesFor(identifier,
            CancellationToken.None).ConfigureAwait(false);


        return result.Take(5);
    }

    private async Task WhenAllWithWenAny()
    {
        var identifiers = StockIdentifier.Text.Split(',', ' ');

        var sockService = new MockStockService();

        var loadingTask = new List<Task<IEnumerable<StockPrice>>>();

        foreach (var identifier in identifiers)
        {
            var loadTask = sockService.GetStockPricesFor(identifier, cancellationTokenSource.Token);
            loadingTask.Add(loadTask);
        }

        var allStockLoadingTask = Task.WhenAll(loadingTask);
        var timeout = Task.Delay(2000);

        var compleleTask = await Task.WhenAny(timeout, allStockLoadingTask);

        if (compleleTask == timeout)
        {
            cancellationTokenSource.Cancel();
            throw new OperationCanceledException("Timeout!");
        }

        Stocks.ItemsSource = allStockLoadingTask.Result.SelectMany(x => x);
    }

    private async Task WhenAllWithWenAnyWithConcurentBag()
    {
        var identifiers = StockIdentifier.Text.Split(',', ' ');

        var sockService = new MockStockService();

        var loadingTask = new List<Task<IEnumerable<StockPrice>>>();

        var stocks = new ConcurrentBag<StockPrice>();

        foreach (var identifier in identifiers)
        {
            var loadTask = sockService.GetStockPricesFor(identifier, cancellationTokenSource.Token);

            loadTask = loadTask.ContinueWith(t =>
            {
                var result = t.Result.Take(5);

                foreach (var stockPrice in result)
                {
                    stocks.Add(stockPrice);
                }

                Dispatcher.Invoke(() =>
                {
                    Stocks.ItemsSource = stocks.ToArray();
                });

                return result;
            });

            loadingTask.Add(loadTask);
        }

        var allStockLoadingTask = Task.WhenAll(loadingTask);
        var timeout = Task.Delay(2000);

        var compleleTask = await Task.WhenAny(timeout, allStockLoadingTask);

        if (compleleTask == timeout)
        {
            cancellationTokenSource.Cancel();
            throw new OperationCanceledException("Timeout!");
        }

        // Stocks.ItemsSource = allStockLoadingTask.Result.SelectMany(x => x);
    }

    private static Task<List<string>> SearchForStocks(CancellationToken cancellationToken)
    {
        return Task.Run(async () =>
        {
            //var lines = File.ReadAllLines("StockPrices_Small.csv");

            //return lines;

            using var steam = new StreamReader(File.OpenRead("StockPrices_Small.csv"));
            var lines = new List<string>();

            while (await steam.ReadLineAsync() is string line)
            {
                // cancellationToken.ThrowIfCancellationRequested();

                if (cancellationToken.IsCancellationRequested)
                    break;

                lines.Add(line);
            }

            return lines;
        }, cancellationToken);
    }


    private async Task GetStocks()
    {

        try
        {
            var store = new DataStore();

            var res = await store.GetStockPrices(StockIdentifier.Text);


            Stocks.ItemsSource = res;
        }
        catch (Exception exception)
        {
            throw;
        }
    }





    private void BeforeLoadingStockData()
    {
        stopwatch.Restart();
        StockProgress.Visibility = Visibility.Visible;
        StockProgress.IsIndeterminate = true;
    }

    private void AfterLoadingStockData()
    {
        StocksStatus.Text = $"Loaded stocks for {StockIdentifier.Text} in {stopwatch.ElapsedMilliseconds}ms";
        StockProgress.Visibility = Visibility.Hidden;
    }

    private void Hyperlink_OnRequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo { FileName = e.Uri.AbsoluteUri, UseShellExecute = true });

        e.Handled = true;
    }

    private void Close_OnClick(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }
}