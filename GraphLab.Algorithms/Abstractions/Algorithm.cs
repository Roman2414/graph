namespace GraphLab.Algorithms.Abstractions;

public abstract class Algorithm (Action notifyHandler)
{
    private readonly SemaphoreSlim _semaphore = new(0,1);
    private Task? _task;

    public bool IsFinished => _task is null || _task.IsCompleted;
    public bool IsRunning=> _task is not null && !_task.IsCompleted;

    protected abstract Task Solve();

    public void Start()
    {
        if (IsRunning)  throw new ApplicationException("Algorithm already running!");

        _task = Solve().ContinueWith(_ =>
        {
            _task = null;
            notifyHandler();
        });
    }

    protected async Task Pause()
    {
        notifyHandler();
        await _semaphore.WaitAsync();
    }

    public void Step() => _semaphore.Release();
}
