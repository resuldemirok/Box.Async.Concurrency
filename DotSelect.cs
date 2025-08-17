using System;
using System.Threading.Tasks;

namespace Box.Async.Concurrency;

public static class DotSelect
{
    public static async Task<int> WhenAny(params Func<Task>[] actions)
    {
        Task[] tasks = new Task[actions.Length];
        for (int i = 0; i < actions.Length; i++)
        {
            tasks[i] = actions[i]();
        }

        var finished = await Task.WhenAny(tasks);
        for (int i = 0; i < tasks.Length; i++)
        {
            if (tasks[i] == finished) return i;
        }
        return -1;
    }
}