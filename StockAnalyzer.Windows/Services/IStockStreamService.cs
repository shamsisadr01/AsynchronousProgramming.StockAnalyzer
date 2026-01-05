using StockAnalyzer.Core.Domain;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace StockAnalyzer.Windows.Services;

public interface IStockStreamService
{
    IAsyncEnumerable<StockPrice> GetAllStockPrice(CancellationToken cancellationToken = default);
}

public class StockStreamService : IStockStreamService
{
    public async IAsyncEnumerable<StockPrice> GetAllStockPrice([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await Task.Delay(500, cancellationToken);

        yield return new StockPrice() { Identifier = "MSFT", Change = 0.5m };


        await Task.Delay(500, cancellationToken);

        yield return new StockPrice() { Identifier = "MSFT", Change = 0.3m };

        await Task.Delay(500, cancellationToken);

        yield return new StockPrice() { Identifier = "GOOG", Change = 0.2m };

        await Task.Delay(500, cancellationToken);

        yield return new StockPrice() { Identifier = "GOOG", Change = 0.5m };
    }
}

public class StockDiskService : IStockStreamService
{
    public async IAsyncEnumerable<StockPrice> GetAllStockPrice(CancellationToken cancellationToken = default)
    {
        using var stream = new StreamReader(File.OpenRead("StockPrices_Small.csv"));

        await stream.ReadLineAsync();

        while (await stream.ReadLineAsync() is string line)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            yield return StockPrice.FromCSV(line);
        }
    }
}