// A page-drawn title bar: the native side starts the move, the edges resize.
using System.Drawing;
using Photino.NET;

return PhotinoApplication.Current.Run(() =>
{
    var window = new PhotinoWindow()
        .SetTitle("Chromeless")
        .SetChromeless(true)
        .SetSize(new Size(900, 620))
        .RegisterWebMessageReceivedHandler((sender, message) =>
        {
            var window = (PhotinoWindow)sender!;

            switch (message)
            {
                case "drag":
                    // Windows and macOS start the move from this call; on Linux the native regions do
                    // it from the real pointer event instead (Wayland requires that).
                    window.BeginWindowDrag();
                    break;
                case "minimize":
                    window.Minimize();
                    break;
                case "close":
                    window.Close();
                    break;
                case "devtools":
                    window.OpenDevTools();
                    break;
            }
        })
        .Load(Path.Combine(AppContext.BaseDirectory, "wwwroot", "index.html"));

    if (OperatingSystem.IsLinux())
    {
        window.SetLinuxChromelessDragRegion(height: 44);
        window.SetLinuxChromelessResizeBorderThickness(8);
    }

    return window;
});
