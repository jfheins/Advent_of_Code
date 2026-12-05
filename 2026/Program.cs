using AoC_2026.Days;
using AoCHelper;
using Core;
using Flurl.Http;
using System.Net;

namespace AoC_2026;

static class Program
{
    static async Task Main()
    {
        if (File.Exists("cookie.secret"))
        {
            var missingDays = AllDays()
                .Select(className =>
                    (dayNumber: className.ParseInts(1).Last(), destPath: $"Inputs/{className}.txt")
                )
                .Where(t => t.dayNumber > 0)
                .ExceptWhere(t => File.Exists(t.destPath))
                .ToList();
            if (missingDays.Count > 0)
            {
                ConfigureProxy();
                var cookie = await File.ReadAllTextAsync("cookie.secret");
                await Task.WhenAll(missingDays.Select(tuple => DownloadDay(tuple, cookie)));
                Console.WriteLine(
                    "Downloaded input for days: "
                        + string.Join(" ", missingDays.Select2((n, _) => n))
                );
            }
        }

        await Solver.SolveLast(c =>
        {
            c.ShowConstructorElapsedTime = true;
            c.ShowTotalElapsedTimePerDay = true;
            c.ElapsedTimeFormatSpecifier = "0.0";
            c.ClearConsole = false;
        });
    }

    private static async ValueTask WarmUp<T>()
        where T : BaseDay, new()
    {
        // Tiered JIT: methods go tier0 -> instrumented (PGO) -> tier1, each step needing ~30 calls
        // and a quiet period of ~100ms before call counting starts. Two rounds get past both steps.
        var instance = new T();
        for (var round = 0; round < 4; round++)
        {
            for (var i = 0; i < 50; i++)
            {
                instance.Clear();
                await instance.Solve_1();
                await instance.Solve_2();
            }

            await Task.Delay(150);
        }
    }

    private static IEnumerable<string> AllDays() =>
        typeof(BaseDay)
            .Assembly.GetTypes()
            .Where(t => t.IsClass && t.IsSubclassOf(typeof(BaseDay)) && !t.IsAbstract)
            .Select(it => it.Name);

    private static void ConfigureProxy()
    {
        var proxy = Environment.GetEnvironmentVariable("HTTPS_PROXY");
        if (!string.IsNullOrWhiteSpace(proxy))
        {
            FlurlHttp.ConfigureClientForUrl("https://adventofcode.com")
                .ConfigureInnerHandler(handler =>
                {
                    handler.Proxy = new WebProxy(proxy);
                    handler.UseProxy = true;
                });
            Console.WriteLine("Using proxy " + proxy);
        }
    }

    private static async Task DownloadDay((int day, string destPath) input, string cookie)
    {
        Console.WriteLine("Fetching Day " + input.day + " input...");
        var url = $"https://adventofcode.com/2026/day/{input.day}/input";
        var res = await url.WithCookie("session", cookie).GetStringAsync();
        await File.WriteAllTextAsync(input.destPath, res);
    }
}
