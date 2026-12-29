namespace ArcadeMania.Core.Legal;

/// <summary>
/// Summary: the text of the copyright and use screen, and the rule for when it shows.
/// Working: the screen shows at start until the person presses Accept for the current
/// <see cref="Version"/>. A higher version of the text shows the screen again.
/// Purpose: plain logic with no MAUI types, so unit tests check it without a device.
/// </summary>
public static class CopyrightNotice
{
    /// <summary>Raise this number when the text changes in a way people must accept again.</summary>
    public const int Version = 1;

    /// <summary>Key under which the accepted version is saved in the app preferences.</summary>
    public const string PreferenceKey = "copyright_accepted_version";

    /// <summary>The screen title.</summary>
    public const string Title = "Copyright and use";

    /// <summary>The owner line shown at the top of the screen.</summary>
    public const string Owner = "Copyright (c) 2026 Rakesh Kumar. All rights reserved.";

    /// <summary>The points of the notice, written for the features of ArcadeMania.</summary>
    public static readonly IReadOnlyList<(string Heading, string Text)> Points =
    [
        ("The app", "ArcadeMania, its 12 game engines, the 10,000 generated game variants, the code, the artwork, the 4K renderer and the name belong to Rakesh Kumar. You may not copy, change, sell, publish, decompile or reverse-engineer them without written permission."),
        ("What you may do", "Install the app on your own devices and play the arcade, simulation and fighting games for your own personal fun."),
        ("Screenshots and videos", "You may share your own screenshots, scores and gameplay videos for non-commercial use, if you name ArcadeMania."),
        ("Controllers", "Xbox, PlayStation and other controller names are the trademarks of their owners. ArcadeMania is not made, approved or sponsored by them."),
        ("Your data", "Best scores and settings stay on your device and are stored encrypted. The app has no login and sends nothing about you to Rakesh Kumar."),
        ("Fair play", "Do not modify the app or its files. A modified copy refuses to run."),
        ("No warranty", "The app is provided as it is, without any warranty. Take breaks during long play sessions."),
        ("Other components", "Third-party parts, such as .NET MAUI, Microsoft.Maui.Graphics and the Cormorant and DM Sans fonts (SIL Open Font Licence), keep their own licences."),
    ];

    /// <summary>
    /// Summary: tells whether the screen must show.
    /// Working: true when nothing was accepted yet (0) or an older version was accepted.
    /// Purpose: one rule for the app start and the tests.
    /// </summary>
    public static bool MustShow(int acceptedVersion) => acceptedVersion < Version;

    /// <summary>
    /// Summary: the full notice as plain text.
    /// Working: the owner line, then each point as "Heading: text" on its own line.
    /// Purpose: screen readers and the tests read one string.
    /// </summary>
    public static string FullText() =>
        Owner + Environment.NewLine + string.Join(Environment.NewLine, Points.Select(p => $"{p.Heading}: {p.Text}"));
}
