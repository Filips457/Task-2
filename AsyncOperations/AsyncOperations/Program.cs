using System.Diagnostics;

namespace AsyncOperations;

public class Program
{
    private static string ProcessData(string dataName)
    {
        Thread.Sleep(3000);
        return $"Обработка {dataName} завершена за 3 секунды синхронно!";
    }

    private static async Task<string> ProcessDataAsync(string dataName)
    {
        await Task.Delay(3000);
        return $"Обработка {dataName} завершена за 3 секунды асинхронно!";
    }

    public static async Task Main()
    {
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        for (int i = 0; i < 3; ++i)
        {
            Console.WriteLine(ProcessData($"File {i + 1}"));
        }
        stopwatch.Stop();
        Console.WriteLine($"Все синхронные операции завершены за {stopwatch.Elapsed.TotalSeconds:F2} секунд!");

        stopwatch.Restart();

        List<Task<string>> tasks = new List<Task<string>>(3);
        for (int i = 0; i < 3; ++i)
            tasks.Add(ProcessDataAsync($"File {i + 1}"));

        foreach (var str in await Task.WhenAll(tasks))
            Console.WriteLine(str);

        stopwatch.Stop();
        Console.WriteLine($"Все асинхронные операции завершены за {stopwatch.Elapsed.TotalSeconds:F2} секунд!");

        Console.ReadKey();

        /*
        Выводы:
        Синхронные операции выполняются последовательно, если запущены в одном потоке.
        Синхронные операции блокируют поток при долгих задачах.
        Асинхронные операции используют планировщик задач и/или пул потоков, при этом не блокируя поток выполнения.
        Асинхронные методы должны возвращать Task(<T>) для того, чтобы их можно было await-ить.
        */
    }
}