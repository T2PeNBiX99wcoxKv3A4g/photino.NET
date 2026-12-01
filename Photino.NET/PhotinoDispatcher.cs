using static Photino.NET.PhotinoWindow;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Photino.NET;

/// <summary>
///     Runs work on the thread that owns the native message loop, so a worker thread can touch a
///     window without asking the browser from the wrong thread.
/// </summary>
public sealed class PhotinoDispatcher
{
    private static readonly CppDispatchDelegate DispatchCallback = Run;
    private static readonly CppReleaseDelegate ReleaseCallback = Release;

    internal PhotinoDispatcher()
    {
    }

    /// <summary>
    ///     Whether the calling thread is the one that owns the message loop.
    /// </summary>
    public bool CheckAccess() => Photino_App_CheckAccess() != 0;

    /// <summary>Throws when the caller is not the loop thread.</summary>
    public void VerifyAccess()
    {
        if (!CheckAccess())
            throw new InvalidOperationException(
                "The calling thread does not own the Photino message loop.");
    }

    /// <summary>
    ///     Runs <paramref name="work" /> on the loop thread and waits for it. Called from the loop
    ///     thread, the work runs immediately.
    /// </summary>
    public void Invoke(Action work)
    {
        ArgumentNullException.ThrowIfNull(work);

        if (CheckAccess())
        {
            work();
            return;
        }

        var handle = GCHandle.Alloc(new DispatchWork(work));

        try
        {
            if (Photino_App_Invoke(Marshal.GetFunctionPointerForDelegate(DispatchCallback), GCHandle.ToIntPtr(handle)) == 0)
                throw new InvalidOperationException(
                    "The application is not running, so the work could not be dispatched.");
        }
        finally
        {
            handle.Free();
        }
    }

    /// <summary>
    ///     Runs <paramref name="work" /> on the loop thread and reports whether it was scheduled.
    /// </summary>
    public bool TryInvoke(Action work)
    {
        ArgumentNullException.ThrowIfNull(work);

        if (CheckAccess())
        {
            work();
            return true;
        }

        var handle = GCHandle.Alloc(new DispatchWork(work));

        try
        {
            return Photino_App_Invoke(Marshal.GetFunctionPointerForDelegate(DispatchCallback),
                GCHandle.ToIntPtr(handle)) != 0;
        }
        finally
        {
            handle.Free();
        }
    }

    /// <summary>
    ///     Queues <paramref name="work" /> for the loop thread and returns immediately. Returns false
    ///     when the application is not running, in which case the work never runs.
    /// </summary>
    public bool BeginInvoke(Action work)
    {
        ArgumentNullException.ThrowIfNull(work);

        var handle = GCHandle.Alloc(new DispatchWork(work));
        var pointer = Marshal.GetFunctionPointerForDelegate(DispatchCallback);
        var release = Marshal.GetFunctionPointerForDelegate(ReleaseCallback);

        if (Photino_App_BeginInvoke(pointer, release, GCHandle.ToIntPtr(handle)) != 0)
            return true;

        handle.Free();
        return false;
    }

    /// <summary>
    ///     Queues <paramref name="work" /> for the loop thread. The task completes when the work has
    ///     run, or faults when it could not be scheduled.
    /// </summary>
    public Task InvokeAsync(Action work, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(work);

        if (CheckAccess())
        {
            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled(cancellationToken);

            try
            {
                work();
                return Task.CompletedTask;
            }
            catch (Exception exception)
            {
                return Task.FromException(exception);
            }
        }

        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled(cancellationToken);

        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        if (!BeginInvoke(() =>
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    completion.TrySetCanceled(cancellationToken);
                    return;
                }

                try
                {
                    work();
                    completion.TrySetResult();
                }
                catch (Exception exception)
                {
                    completion.TrySetException(exception);
                }
            }))
        {
            completion.TrySetException(
                new InvalidOperationException("The application is not running, so the work could not be dispatched."));
        }

        return completion.Task;
    }

    /// <summary>
    ///     Queues <paramref name="work" /> and completes with its result on the loop thread.
    /// </summary>
    public Task<TResult> InvokeAsync<TResult>(Func<TResult> work, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(work);

        if (CheckAccess())
        {
            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled<TResult>(cancellationToken);

            try
            {
                return Task.FromResult(work());
            }
            catch (Exception exception)
            {
                return Task.FromException<TResult>(exception);
            }
        }

        var completion = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);

        if (!BeginInvoke(() =>
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    completion.TrySetCanceled(cancellationToken);
                    return;
                }

                try
                {
                    completion.TrySetResult(work());
                }
                catch (Exception exception)
                {
                    completion.TrySetException(exception);
                }
            }))
        {
            completion.TrySetException(
                new InvalidOperationException("The application is not running, so the work could not be dispatched."));
        }

        return completion.Task;
    }

    /// <summary>What the native dispatcher has queued, and how often scheduling failed.</summary>
    public PhotinoDispatcherStats GetStats()
    {
        var size = Marshal.SizeOf<PhotinoDispatchStatistics>();
        var memory = Marshal.AllocHGlobal(size);

        try
        {
            Marshal.StructureToPtr(new PhotinoDispatchStatistics
            {
                Size = (uint)size
            }, memory, false);

            if (Photino_App_GetDispatchStats(memory) == 0)
                return default;

            var statistics = Marshal.PtrToStructure<PhotinoDispatchStatistics>(memory);

            return new PhotinoDispatcherStats(
                statistics.Pending,
                statistics.Pickups,
                statistics.InvokeFailures,
                statistics.BeginInvokeFailures);
        }
        finally
        {
            Marshal.FreeHGlobal(memory);
        }
    }

    private sealed class DispatchWork(Action work)
    {
        internal Action Work { get; } = work;
    }

    /// <summary>
    ///     Runs one queued callback. The state is released here, because a callback the dispatcher
    ///     never got to is released by the native side instead.
    /// </summary>
    private static void Run(IntPtr state)
    {
        var handle = GCHandle.FromIntPtr(state);

        try
        {
            try
            {
                if (handle.Target is DispatchWork work)
                    work.Work();
            }
            catch (Exception exception)
            {
                // Reported on the loop thread: an exception must never cross the native boundary.
                PhotinoApplication.Current.ReportDispatcherException(exception);
            }
        }
        finally
        {
            handle.Free();
        }
    }

    /// <summary>Releases a callback the loop ended before running.</summary>
    private static void Release(IntPtr state)
    {
        if (GCHandle.FromIntPtr(state) is var handle && handle.IsAllocated)
            handle.Free();
    }
}

/// <summary>One reading of the native dispatcher's counters.</summary>
public readonly record struct PhotinoDispatcherStats(
    uint Pending,
    ulong Pickups,
    ulong InvokeFailures,
    ulong BeginInvokeFailures);
