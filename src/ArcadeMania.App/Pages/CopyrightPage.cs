using ArcadeMania.App.Services;
using ArcadeMania.Core.Legal;

namespace ArcadeMania.App.Pages;

/// <summary>
/// Summary: the copyright and use screen with Accept and Exit buttons.
/// Working: shows <see cref="CopyrightNotice"/> in scrolling cards. Accept saves the accepted
/// version and calls the action that opens the app. Exit closes the app. The phone Back button
/// and the controller Back button stay on this screen; it never closes by itself.
/// Purpose: the first start shows the terms until the person accepts them.
/// </summary>
public sealed class CopyrightPage : BasePage
{
    readonly Action _onAccepted;
    readonly ActivityIndicator _busy = new() { IsRunning = false, IsVisible = false, HeightRequest = 32, WidthRequest = 32 };
    bool _accepting;

    /// <summary>
    /// Summary: builds the screen.
    /// Working: a title, the owner line, one card per point, then Exit and Accept in a bottom bar
    /// that stays visible on phones, tablets, TVs and desktop windows. Buttons come from
    /// <see cref="BasePage.Btn"/>, so they get the hand cursor and controller focus.
    /// Purpose: <paramref name="onAccepted"/> opens the normal app after the person accepts.
    /// </summary>
    public CopyrightPage(Action onAccepted)
    {
        _onAccepted = onAccepted;
        IsRoot = true;
        Title = CopyrightNotice.Title;
        _busy.SetDynamicResource(ActivityIndicator.ColorProperty, "Accent");

        var list = new VerticalStackLayout { Spacing = 12, Padding = new Thickness(20, 28, 20, 12), MaximumWidthRequest = 900 };
        var heading = MakeLabel(CopyrightNotice.Title, Theme.Heading, 40, "Accent2", bold: true);
        SemanticProperties.SetHeadingLevel(heading, SemanticHeadingLevel.Level1);
        list.Add(heading);
        list.Add(MakeLabel(CopyrightNotice.Owner, Theme.Body, 15, "Muted"));
        foreach (var (title, text) in CopyrightNotice.Points)
        {
            var card = new Border { Padding = 14, StrokeThickness = 1, StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 14 } };
            card.SetDynamicResource(Border.BackgroundColorProperty, "Surface");
            card.SetDynamicResource(Border.StrokeProperty, "Border");
            card.Content = new VerticalStackLayout { Spacing = 4, Children = { MakeLabel(title, Theme.Body, 17, "Text", bold: true), MakeLabel(text, Theme.Body, 15, "Muted") } };
            list.Add(card);
        }
        list.Add(MakeLabel("Press Accept to agree and open the app, or Exit to close it.", Theme.Body, 14, "Muted"));

        var exit = Btn("✕ Exit", SafeExit);
        exit.AutomationId = "CopyrightExit";
        var accept = Btn("✓ Accept", OnAccept, primary: true);
        accept.AutomationId = "CopyrightAccept";
        var bar = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.Center, Spacing = 14, Padding = new Thickness(12, 10), Children = { exit, _busy, accept } };
        bar.SetDynamicResource(BackgroundColorProperty, "Bg");

        Content = new Grid
        {
            RowDefinitions = { new(GridLength.Star), new(GridLength.Auto) },
            Children = { new ScrollView { Content = list }.Row(0), bar.Row(1) }
        };
    }

    /// <summary>
    /// Summary: makes a themed label.
    /// Working: sets font, size, word wrap and a dynamic text colour key.
    /// Purpose: the notice text follows the Day/Night theme like the rest of the app.
    /// </summary>
    static Label MakeLabel(string text, string font, double size, string colorKey, bool bold = false)
    {
        var l = new Label { Text = text, FontFamily = font, FontSize = size, LineBreakMode = LineBreakMode.WordWrap, FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None };
        l.SetDynamicResource(Label.TextColorProperty, colorKey);
        return l;
    }

    /// <summary>
    /// Summary: saves the acceptance and opens the app.
    /// Working: shows the loader, saves the version, then runs the open action once. A second
    /// press while it works does nothing. Any error is logged and the screen stays.
    /// Purpose: a slow device never opens the app twice, and nothing crashes here.
    /// </summary>
    async void OnAccept()
    {
        if (_accepting) return;
        _accepting = true;
        _busy.IsVisible = _busy.IsRunning = true;
        try
        {
            Preferences.Default.Set(CopyrightNotice.PreferenceKey, CopyrightNotice.Version);
            await Task.Yield();
            _onAccepted();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Copyright accept failed: {ex}");
            _accepting = false;
        }
        finally
        {
            _busy.IsVisible = _busy.IsRunning = false;
        }
    }

    /// <summary>
    /// Summary: closes the app from the Exit button.
    /// Working: calls <see cref="AppServices.ExitApp"/> inside a try block.
    /// Purpose: Exit closes the app cleanly and never crashes.
    /// </summary>
    static void SafeExit()
    {
        try { AppServices.ExitApp(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Copyright exit failed: {ex}"); }
    }

    /// <summary>
    /// Summary: keeps the screen open on the phone Back button.
    /// Working: returns true, which tells Android that the press was handled.
    /// Purpose: Back never closes the app here. Only Exit closes it.
    /// </summary>
    protected override bool OnBackButtonPressed() => true;

    /// <summary>
    /// Summary: controller and keyboard navigation for this screen.
    /// Working: ignores Back (Esc, B, View, Share); every other command uses the normal focus handling.
    /// Purpose: a controller Back press never leaves or closes the copyright screen.
    /// </summary>
    protected override void HandleNav(NavCommand cmd)
    {
        if (cmd == NavCommand.Back) return;
        base.HandleNav(cmd);
    }
}
