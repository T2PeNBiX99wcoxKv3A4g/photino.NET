// No class, no [STAThread]: this is the whole application.
using System.Drawing;
using Photino.NET;

return PhotinoApplication.Current.Run(() =>
{
    var window = new PhotinoWindow()
        .SetTitle("Hello")
        .SetUseOsDefaultSize(false)
        .SetSize(new Size(900, 620))
        .Center()
        .RegisterWebMessageReceivedHandler((sender, message) =>
        {
            if (message == "devtools")
                ((PhotinoWindow)sender!).OpenDevTools();
        })
        .Load(Path.Combine(AppContext.BaseDirectory, "wwwroot", "index.html"));

    return window;
});
