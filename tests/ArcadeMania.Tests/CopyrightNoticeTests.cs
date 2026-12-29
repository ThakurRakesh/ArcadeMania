using ArcadeMania.Core.Legal;

namespace ArcadeMania.Tests;

/// <summary>
/// Summary: unit tests for the copyright screen rule and text.
/// Working: calls <see cref="CopyrightNotice"/> with accepted versions and reads its text.
/// Purpose: the screen shows when it must, hides after Accept, and the text stays correct.
/// </summary>
public class CopyrightNoticeTests
{
    /// <summary>Summary: nothing accepted. Working: version 0. Purpose: first start shows the screen.</summary>
    [Fact]
    public void MustShow_WhenNothingAccepted() => Assert.True(CopyrightNotice.MustShow(0));

    /// <summary>Summary: current version accepted. Working: passes Version. Purpose: the screen hides after Accept.</summary>
    [Fact]
    public void Hides_AfterCurrentVersionAccepted() => Assert.False(CopyrightNotice.MustShow(CopyrightNotice.Version));

    /// <summary>Summary: older version accepted. Working: passes Version - 1. Purpose: a higher notice version shows the screen again.</summary>
    [Fact]
    public void ShowsAgain_WhenNoticeVersionIsHigher() => Assert.True(CopyrightNotice.MustShow(CopyrightNotice.Version - 1));

    /// <summary>Summary: owner line. Working: reads FullText. Purpose: the owner and rights line is always present.</summary>
    [Fact]
    public void FullText_HasOwnerLine() =>
        Assert.Contains("Copyright (c) 2026 Rakesh Kumar. All rights reserved.", CopyrightNotice.FullText());

    /// <summary>Summary: third-party line. Working: reads FullText. Purpose: other components keep their own licences.</summary>
    [Fact]
    public void FullText_MentionsThirdPartyLicences() =>
        Assert.Contains("own licences", CopyrightNotice.FullText());

    /// <summary>Summary: no company branding. Working: case-insensitive search. Purpose: the notice never names ZARQEV.</summary>
    [Fact]
    public void FullText_HasNoZarqevBranding() =>
        Assert.DoesNotContain("zarqev", CopyrightNotice.FullText(), StringComparison.OrdinalIgnoreCase);
}
