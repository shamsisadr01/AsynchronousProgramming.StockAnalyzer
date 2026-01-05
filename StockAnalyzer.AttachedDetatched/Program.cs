
Console.WriteLine("Starting");

var task = Task.Factory.StartNew(async () =>
{
    await Task.Delay(2000);

    return "Pluralsight";
}, default, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default).Unwrap();

var result = await task;

Console.WriteLine("Completed");

Console.ReadLine();
