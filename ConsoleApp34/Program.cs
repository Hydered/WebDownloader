using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class WebDownloader
{
    static async Task Main()
    {
        Console.WriteLine("Введите URL-адреса для скачивания:");
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Не указаны URL-адреса");
            return;
        }

        string[] urls = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var results = new ConcurrentBag<(string Url, bool Success, string Message)>();

        var tasks = new Task[urls.Length];
        for (int i = 0; i < urls.Length; i++)
        {
            string url = urls[i];
            tasks[i] = Task.Run(async () =>
            {
                try
                {
                    string fileName = GetFileNameFromUrl(url);
                    await DownloadAndSaveAsync(url, fileName);
                    results.Add((url, true, $"Сохранено в {fileName}"));
                }
                catch (Exception ex)
                {
                    results.Add((url, false, $"Ошибка: {ex.Message}"));
                }
            });
        }

        await Task.WhenAll(tasks);

        Console.WriteLine("\nРезультаты загрузки:");
        foreach (var result in results)
        {
            Console.WriteLine($"{result.Url} - {result.Message}");
        }

        await SaveReportAsync(results);
        Console.WriteLine("\nОтчёт сохранён в report.txt");
    }

    static async Task DownloadAndSaveAsync(string url, string fileName)
    {
        using var client = new HttpClient();
        string content = await client.GetStringAsync(url);
        await File.WriteAllTextAsync(fileName, content);
    }

    static string GetFileNameFromUrl(string url)
    {
        string host = new Uri(url).Host;
        return host.Replace(".", "_") + ".html";
    }

    static async Task SaveReportAsync(ConcurrentBag<(string Url, bool Success, string Message)> results)
    {
        using var writer = new StreamWriter("report.txt");
        foreach (var result in results)
        {
            await writer.WriteLineAsync($"{result.Url} - {result.Message}");
        }
    }
}