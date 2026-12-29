// ToastHost.cs — 右上角浮窗提示的 WinUI 宿主
// ToastHost.cs — the WinUI host for top-right notifications

using MIDITap.App.Services;
using MIDITap.Core.Notifications;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace MIDITap.App.Controls;

/// <summary>用 WinUI 3 原生 InfoBar 呈现 ToastService 的消息 / Renders ToastService messages with native WinUI 3 InfoBar</summary>
public sealed class ToastHost : UserControl
{
    private readonly StackPanel _stack = new() { Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
    private readonly Dictionary<InfoBar, DispatcherTimer> _timers = new();
    private readonly Dictionary<InfoBar, ToastMessage> _messages = new();

    public ToastHost()
    {
        HorizontalAlignment = HorizontalAlignment.Right;
        VerticalAlignment = VerticalAlignment.Top;
        IsTabStop = false;
        Content = _stack;
        ToastService.Raised += OnRaised;
        ToastService.Cleared += Clear;
        ThemeService.Changed += OnThemeChanged;
        Unloaded += (_, _) =>
        {
            ToastService.Raised -= OnRaised;
            ToastService.Cleared -= Clear;
            ThemeService.Changed -= OnThemeChanged;
            Clear();
        };
    }

    private void OnRaised(ToastMessage message) => AppServices.RunOnUi(() => Add(message));

    private void OnThemeChanged()
        => AppServices.RunOnUi(() =>
        {
            var background = ResolveBackground();
            foreach (var bar in _messages.Keys)
            {
                bar.Background = background;
            }
        });

    public void Clear()
    {
        foreach (var timer in _timers.Values)
        {
            timer.Stop();
        }
        _timers.Clear();
        _messages.Clear();
        _stack.Children.Clear();
    }

    private void Add(ToastMessage message)
    {
        foreach (var existing in _messages)
        {
            if (!SameMessage(existing.Value, message))
            {
                continue;
            }
            if (_timers.TryGetValue(existing.Key, out var running))
            {
                running.Stop();
                running.Start();
            }
            return;
        }

        while (_stack.Children.Count >= ToastPolicy.MaxVisible)
        {
            RemoveOldest();
        }

        var bar = BuildInfoBar(message);
        _stack.Children.Add(bar);
        _messages[bar] = message;
        var delay = ToastPolicy.AutoDismissAfter(message.Severity, message.Action is not null);
        if (delay is not { } after)
        {
            return;
        }

        var timer = new DispatcherTimer { Interval = after };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            Dismiss(bar);
        };
        _timers[bar] = timer;
        timer.Start();
    }

    private InfoBar BuildInfoBar(ToastMessage message)
    {
        var bar = new InfoBar
        {
            IsOpen = true,
            IsClosable = true,
            Severity = ToInfoBarSeverity(message.Severity),
            Message = string.IsNullOrEmpty(message.Message)
                ? message.Title
                : message.Title + Environment.NewLine + message.Message,
            HorizontalAlignment = HorizontalAlignment.Right,
            MinWidth = 280,
            MaxWidth = 440,
            CornerRadius = new CornerRadius(8),
            Background = ResolveBackground(),
        };
        bar.CloseButtonClick += (_, _) => Dismiss(bar);
        if (message.Action is not null && !string.IsNullOrWhiteSpace(message.ActionLabel))
        {
            var action = new Button { Content = message.ActionLabel };
            action.Click += (_, _) =>
            {
                Dismiss(bar);
                try
                {
                    message.Action();
                }
                catch
                {
                    // 通知操作失败不能影响应用主流程
                    // A notification action failure must not affect the main application flow
                }
            };
            bar.ActionButton = action;
        }
        return bar;
    }

    private void RemoveOldest()
    {
        if (_stack.Children.Count > 0 && _stack.Children[0] is InfoBar oldest)
        {
            Dismiss(oldest);
        }
    }

    private void Dismiss(InfoBar bar)
    {
        if (_timers.Remove(bar, out var timer))
        {
            timer.Stop();
        }
        _messages.Remove(bar);
        _stack.Children.Remove(bar);
        bar.IsOpen = false;
    }

    private static bool SameMessage(ToastMessage a, ToastMessage b)
        => a.Severity == b.Severity && a.Title == b.Title && a.Message == b.Message && a.ActionLabel == b.ActionLabel;

    private static InfoBarSeverity ToInfoBarSeverity(ToastSeverity severity) => severity switch
    {
        ToastSeverity.Success => InfoBarSeverity.Success,
        ToastSeverity.Warning => InfoBarSeverity.Warning,
        ToastSeverity.Error => InfoBarSeverity.Error,
        _ => InfoBarSeverity.Informational,
    };

    private static Brush ResolveBackground()
    {
        var themed = ThemeService.Brush("MiditapSurfaceAltBrush");
        if (themed is not null)
        {
            return themed;
        }

        if (Application.Current?.Resources.ThemeDictionaries["HighContrast"] is ResourceDictionary highContrast
            && highContrast["MiditapSurfaceAltBrush"] is Brush contrast)
        {
            return contrast;
        }

        if (Application.Current?.Resources["SystemColorWindowColorBrush"] is Brush systemWindow)
        {
            return systemWindow;
        }

        return new SolidColorBrush(Microsoft.UI.Colors.White);
    }
}
