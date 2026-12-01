using System.Runtime.InteropServices;
using Photino.NET;
using Xunit;

namespace Photino.NET.Tests;

/// <summary>
///     The checks that need the native library. They skip themselves when it is not beside the test
///     assembly, so a plain `dotnet test` still runs the rest.
/// </summary>
public class NativeContractTests
{
    private static bool NativeIsThere() =>
        File.Exists(Path.Combine(AppContext.BaseDirectory, "Photino.Native.dll"))
        || File.Exists(Path.Combine(AppContext.BaseDirectory, "libPhotino.Native.so"))
        || File.Exists(Path.Combine(AppContext.BaseDirectory, "libPhotino.Native.dylib"));

    [Fact]
    public void The_native_library_was_built_for_this_record()
    {
        if (!NativeIsThere())
            return;

        Assert.Equal(PhotinoNativeParameters.AbiVersionValue, PhotinoApplication.NativeAbiVersion);
        Assert.Equal((nuint)Marshal.SizeOf<PhotinoNativeParameters>(), PhotinoApplication.NativeRecordSize);
        Assert.Equal((nuint)Marshal.SizeOf<PhotinoAppParameters>(), PhotinoApplication.NativeApplicationRecordSize);
        Assert.Equal((nuint)Marshal.SizeOf<PhotinoRuntimeParameters>(), PhotinoApplication.NativeRuntimeInfoRecordSize);
    }

    [Fact]
    public void The_runtime_info_is_filled_in()
    {
        if (!NativeIsThere())
            return;

        var info = PhotinoApplication.Current.GetRuntimeInfo();

        Assert.NotEqual(PhotinoPlatform.Unknown, info.Platform);
        Assert.False(string.IsNullOrWhiteSpace(info.OsName));
        Assert.False(string.IsNullOrWhiteSpace(info.NativeVersion));
        Assert.False(string.IsNullOrWhiteSpace(info.WebViewEngine));
    }

    [Fact]
    public void The_dispatcher_reports_a_foreign_thread()
    {
        if (!NativeIsThere())
            return;

        // No loop has started, so nothing owns it and no thread is the loop thread.
        Assert.False(PhotinoApplication.Current.Dispatcher.CheckAccess());

        var invoked = false;

        Assert.False(PhotinoApplication.Current.Dispatcher.TryInvoke(() => invoked = true));
        Assert.False(invoked);
    }

    [Fact]
    public void The_dispatch_counters_start_at_zero()
    {
        if (!NativeIsThere())
            return;

        var stats = PhotinoApplication.Current.Dispatcher.GetStats();

        Assert.Equal(0u, stats.Pending);
    }
}
