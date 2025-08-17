using System;
using System.Threading.Tasks;

namespace Box.Async.Concurrency;

public static class DotRoutine
{
    public static void Run(Action action)
    {
        Task.Run(action);
    }

    public static void Run(Func<Task> action)
    {
        Task.Run(action);
    }
}
