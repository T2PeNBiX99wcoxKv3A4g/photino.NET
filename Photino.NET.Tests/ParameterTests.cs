using System.Drawing;
using Photino.NET;
using Xunit;

namespace Photino.NET.Tests;

/// <summary>
///     The parts of the contract that can be checked without opening a window: the argument record,
///     the value ranges the native side reads, and the record layout.
/// </summary>
public class ParameterTests
{
    private static PhotinoNativeParameters Valid() => new()
    {
        StartUrl = "index.html",
        Title = "Test",
        Width = 800,
        Height = 600,
        MaxWidth = int.MaxValue,
        MaxHeight = int.MaxValue
    };

    [Fact]
    public void A_valid_record_has_no_errors_and_carries_its_size()
    {
        var parameters = Valid();

        var errors = parameters.GetParamErrors();

        Assert.Empty(errors);
        Assert.Equal((uint)System.Runtime.InteropServices.Marshal.SizeOf<PhotinoNativeParameters>(), parameters.Size);
        Assert.Equal(PhotinoNativeParameters.AbiVersionValue, parameters.AbiVersion);
    }

    [Fact]
    public void A_record_without_a_start_page_is_refused()
    {
        var parameters = Valid();
        parameters.StartUrl = null;
        parameters.StartString = null;

        Assert.Contains(parameters.GetParamErrors(), error => error.Contains("StartUrl or StartString"));
    }

    [Fact]
    public void An_html_start_string_is_enough()
    {
        var parameters = Valid();
        parameters.StartUrl = null;
        parameters.StartString = "<html></html>";

        Assert.Empty(parameters.GetParamErrors());
    }

    [Fact]
    public void Maximized_and_minimized_cannot_be_combined()
    {
        var parameters = Valid();
        parameters.Maximized = true;
        parameters.Minimized = true;

        Assert.Contains(parameters.GetParamErrors(), error => error.Contains("maximized and minimized"));
    }

    [Fact]
    public void Full_screen_cannot_be_combined_with_the_window_states()
    {
        var parameters = Valid();
        parameters.FullScreen = true;
        parameters.Minimized = true;

        Assert.Contains(parameters.GetParamErrors(), error => error.Contains("FullScreen"));
    }

    [Fact]
    public void A_missing_icon_file_is_reported()
    {
        var parameters = Valid();
        parameters.WindowIconFile = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.ico");

        Assert.Contains(parameters.GetParamErrors(), error => error.Contains("cannot be found"));
    }

    [Fact]
    public void A_chromeless_window_needs_an_explicit_size_on_windows()
    {
        if (!OperatingSystem.IsWindows())
            return;

        var parameters = Valid();
        parameters.Chromeless = true;
        parameters.UseOsDefaultSize = true;

        Assert.Contains(parameters.GetParamErrors(), error => error.Contains("Chromeless"));
    }

    [Fact]
    public void A_chromeless_window_that_keeps_the_frame_can_use_the_os_defaults()
    {
        if (!OperatingSystem.IsWindows())
            return;

        var parameters = Valid();
        parameters.Chromeless = true;
        parameters.ChromelessKeepFrame = true;
        parameters.UseOsDefaultLocation = true;
        parameters.UseOsDefaultSize = true;

        Assert.DoesNotContain(parameters.GetParamErrors(), error => error.Contains("Chromeless"));
    }
}

/// <summary>How the diagnostics record reads back.</summary>
public class RuntimeInfoTests
{
    [Fact]
    public void ToString_names_the_engine_and_the_native_version()
    {
        var info = new PhotinoRuntimeInfo(
            PhotinoPlatform.Windows,
            "Windows",
            "11",
            "x64",
            "1.2.3",
            "WebView2",
            "120.0",
            "");

        var text = info.ToString();

        Assert.Contains("Windows 11", text);
        Assert.Contains("native 1.2.3", text);
        Assert.Contains("WebView2 120.0", text);
    }

    [Fact]
    public void An_unknown_engine_still_reads_back()
    {
        var info = new PhotinoRuntimeInfo(PhotinoPlatform.Linux, "Linux", "", "x64", "0", "WebKitGTK", "", "");

        Assert.Contains("WebKitGTK", info.ToString());
        Assert.Equal("", info.WebViewVersion);
    }

    [Fact]
    public void Unknown_is_all_empty()
    {
        Assert.Equal(PhotinoPlatform.Unknown, PhotinoRuntimeInfo.Unknown.Platform);
        Assert.Equal("", PhotinoRuntimeInfo.Unknown.NativeVersion);
    }
}

/// <summary>The values both sides agree on, and the layout of the record that carries them.</summary>
public class ContractTests
{
    [Fact]
    public void Window_states_match_the_native_values()
    {
        Assert.Equal(0, (int)PhotinoWindowState.Normal);
        Assert.Equal(1, (int)PhotinoWindowState.Minimized);
        Assert.Equal(2, (int)PhotinoWindowState.Maximized);
        Assert.Equal(3, (int)PhotinoWindowState.FullScreen);
    }

    [Fact]
    public void Shutdown_reasons_match_the_native_values()
    {
        Assert.Equal(0, (int)PhotinoShutdownReason.Application);
        Assert.Equal(1, (int)PhotinoShutdownReason.Logoff);
        Assert.Equal(2, (int)PhotinoShutdownReason.SystemShutdown);
        Assert.Equal(3, (int)PhotinoShutdownReason.Unknown);
    }

    [Fact]
    public void A_layout_region_has_the_native_layout()
    {
        // Six ints, two alignment bytes and two of padding, matching the native record.
        Assert.Equal(28, System.Runtime.InteropServices.Marshal.SizeOf<PhotinoLayoutRegion>());
    }

    [Fact]
    public void The_application_without_a_window_refuses_to_run()
    {
        Assert.Throws<InvalidOperationException>(() => PhotinoApplication.Current.Run());
    }
}
