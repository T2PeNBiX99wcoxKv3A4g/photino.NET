namespace Photino.NET;

/// <summary>
///     Native notifications: a Windows toast or the desktop's own service on Linux, with the action a
///     click reports back.
/// </summary>
/// <remarks>
///     <para>
///         A notification needs an application id, not a window: call <see cref="Attach" /> once the
///         window exists, or set <see cref="AppId" /> before anything is shown. Notifications raised
///         before that are not lost — the newest per key waits and is delivered when the id arrives,
///         so a service can announce a startup failure before there is a window to announce it in.
///     </para>
///     <para>
///         Repeats of the same key are suppressed for <see cref="Debounce" />, which keeps one event
///         from producing a burst of identical notifications.
///     </para>
/// </remarks>
public static class PhotinoNotifications
{
    /// <summary>Beyond this many keys the debounce table is pruned; a key is cheap, a leak is not.</summary>
    private const int MaxKeys = 512;

    /// <summary>Enough for the handful of events a startup can raise, without growing forever.</summary>
    private const int MaxPending = 32;

    private static readonly object Gate = new();
    private static readonly Dictionary<string, long> Last = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, PendingNotification> Pending = new(StringComparer.Ordinal);

    private static TimeSpan _debounce = TimeSpan.FromSeconds(15);
    private static string? _appId;
    private static string? _iconFile;
    private static bool _enabled = true;

    /// <summary>The application id notifications are attributed to; null until one is known.</summary>
    public static string? AppId
    {
        get
        {
            lock (Gate)
                return _appId;
        }
        set
        {
            PendingNotification[] queued;

            lock (Gate)
            {
                _appId = string.IsNullOrWhiteSpace(value) ? null : value;
                queued = _appId is null ? [] : [.. Pending.Values];
                Pending.Clear();
            }

            Apply();

            foreach (var notification in queued)
                Show(notification.ToNotification());
        }
    }

    /// <summary>The icon the notification shows; null uses the application's own.</summary>
    public static string? IconFile
    {
        get
        {
            lock (Gate)
                return _iconFile;
        }
        set
        {
            lock (Gate)
                _iconFile = string.IsNullOrWhiteSpace(value) ? null : value;

            Apply();
        }
    }

    /// <summary>Whether notifications are shown at all.</summary>
    public static bool Enabled
    {
        get
        {
            lock (Gate)
                return _enabled;
        }
        set
        {
            lock (Gate)
                _enabled = value;

            Apply();
        }
    }

    /// <summary>How long the same key is ignored after it was shown. Defaults to 15 seconds.</summary>
    public static TimeSpan Debounce
    {
        get
        {
            lock (Gate)
                return _debounce;
        }
        set
        {
            lock (Gate)
                _debounce = value < TimeSpan.Zero ? TimeSpan.Zero : value;
        }
    }

    /// <summary>
    ///     Takes the application id and icon from <paramref name="window" /> and sends whatever waited
    ///     for them. Call this once the native window exists; <see cref="AppId" /> is the windowless
    ///     way to do the same.
    /// </summary>
    public static void Attach(PhotinoWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);

        lock (Gate)
        {
            _appId = window.NotificationRegistrationId is { Length: > 0 } id ? id : window.Title;
            _iconFile ??= window.IconFile;
        }

        AppId = AppId;
    }

    /// <summary>
    ///     Raised when a shown notification is clicked. The argument is the action it was created
    ///     with, so an app can open the page it belongs to.
    /// </summary>
    public static event Action<string>? Activated;

    /// <summary>
    ///     Shows a notification, unless the same text was shown within <see cref="Debounce" />. Before
    ///     an application id is known the newest message per key waits.
    /// </summary>
    public static void Notify(string title, string message, PhotinoNotificationOptions? options = null) =>
        NotifyKeyed($"{title}\u0000{message}", title, message, options);

    /// <summary>
    ///     Shows a notification keyed by <paramref name="key" />, so repeats of that key are debounced
    ///     even when the text changes.
    /// </summary>
    public static void NotifyKeyed(string key, string title, string message, PhotinoNotificationOptions? options = null)
    {
        var now = Environment.TickCount64;

        lock (Gate)
        {
            if (Last.TryGetValue(key, out var last) && now - last < (long)_debounce.TotalMilliseconds)
                return;

            Last[key] = now;
            Prune(now);

            if (_appId is null)
            {
                Pending[key] = new(title, message, options);
                TrimPending();
                return;
            }
        }

        // Show is called outside the lock: a handler may raise another notification.
        Show(new()
        {
            Title = title,
            Body = message,
            Action = options?.Action,
            ButtonText = options?.ButtonText,
            ImagePath = options?.ImagePath,
            Attribution = options?.Attribution
        });
    }

    /// <summary>Shows a notification now, without debouncing or waiting for an application id.</summary>
    public static bool Show(PhotinoNotification notification)
    {
        ArgumentNullException.ThrowIfNull(notification);

        if (AppId is null)
            return false;

        var clicked = notification.Activated;

        var shown = PhotinoWindow.ShowNotification(notification, action =>
        {
            clicked?.Invoke(action);

            try
            {
                Activated?.Invoke(action);
            }
            catch
            {
                // A click handler must never take the caller down.
            }
        });

        return shown;
    }

    /// <summary>Hands the current settings to the native layer; cheap, so it runs on every change.</summary>
    private static void Apply()
    {
        // The application-level notification surface needs the same identity, and it is what reports
        // a click when the managed side uses PhotinoApplication.ShowNotification.
        var application = PhotinoApplication.Current;

        application.NotificationRegistrationId = AppId ?? "";
        application.AppIcon = IconFile ?? "";

        PhotinoWindow.ConfigureNotifications(
            AppId ?? "",
            IconFile ?? "",
            Enabled);
    }

    /// <summary>Drops keys that are older than the debounce window once the table grows large.</summary>
    private static void Prune(long now)
    {
        if (Last.Count <= MaxKeys)
            return;

        var threshold = now - (long)_debounce.TotalMilliseconds;

        foreach (var key in Last.Where(pair => pair.Value < threshold).Select(pair => pair.Key).ToArray())
            Last.Remove(key);
    }

    private static void TrimPending()
    {
        while (Pending.Count > MaxPending)
            Pending.Remove(Pending.Keys.First());
    }

    private readonly record struct PendingNotification(string Title, string Message, PhotinoNotificationOptions? Options)
    {
        public PhotinoNotification ToNotification() => new()
        {
            Title = Title,
            Body = Message,
            Action = Options?.Action,
            ButtonText = Options?.ButtonText,
            ImagePath = Options?.ImagePath,
            Attribution = Options?.Attribution
        };
    }
}