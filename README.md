# Box.Async.Concurrency

Box.Async.Concurrency is a simple and useful concurrency library for .NET that provides lightweight asynchronous threads (similar to goroutines) and channel-based communication. It simplifies asynchronous programming with Go-like routine, channel, and select constructs, without the hassle of task and channel details.

With Box.Async.Concurrency, you can:
- Run lightweight asynchronous routines (DotRoutine) without dealing with Tasks or threads directly
- Create and manage channels (DotChannel<T>) for safe, asynchronous message passing
- Coordinate multiple routines using a DotSelect-style mechanism to handle the first completed action
- Easily implement producer-consumer patterns, pipelines, or other concurrent workflows
- Use a simple, strongly-typed, and easy-to-use package to write Go-like concurrency patterns in .NET

---

## Installation

You can install the package via NuGet:

```powershell
dotnet add package Box.Async.Concurrency
```

---

## Example Usage

Below is an example of how to use Box.Async.Concurrency:

```csharp
using System;
using System.Threading.Tasks;
using Box.Async.Concurrency;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Dot Async Demo ===");

        var ch = DotChannel<int>.Create();

        // Producer
        DotRoutine.Run(async () =>
        {
            for (int i = 1; i <= 5; i++)
            {
                ch.Send(i);
                Console.WriteLine($"[Producer] Sent {i}");
                await Task.Delay(300);
            }
            ch.Close();
        });

        // Consumer 1
        DotRoutine.Run(async () =>
        {
            await foreach (var item in ch)
            {
                Console.WriteLine($"[Consumer1] Received {item}");
            }
        });

        // Consumer 2
        DotRoutine.Run(async () =>
        {
            await foreach (var item in ch)
            {
                Console.WriteLine($"[Consumer2] Received {item}");
            }
        });

        // DotSelect
        int idx = await DotSelect.WhenAny(
            async () => { await Task.Delay(700); Console.WriteLine("Action1 done"); },
            async () => { await Task.Delay(1200); Console.WriteLine("Action2 done"); }
        );
        Console.WriteLine($"First completed action index: {idx}");

        await Task.Delay(2000);
        Console.WriteLine("=== Demo Finished ===");
    }
}

```