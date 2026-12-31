using System;
using Enigma.Icons.Phosphor;
using Enigma.Launchpad.Core.Shortcuts;

namespace Enigma.Launchpad.Desktop.ViewModels.Pages;

/// <summary>
/// A kind of group, as the New group menu and the group cards name it.
/// </summary>
/// <param name="Kind">The kind.</param>
public sealed record GroupKindOption(ShortcutKind Kind)
{
    /// <summary>
    /// Gets what the menu calls the kind: "Applications", "Folders", "Links", "Documents".
    /// </summary>
    public string Title => Kind switch
    {
        ShortcutKind.Application => "Applications",
        ShortcutKind.Directory => "Folders",
        ShortcutKind.Document => "Documents",
        _ => "Links",
    };

    /// <summary>
    /// Gets the kind's glyph.
    /// </summary>
    public PhosphorIcon Glyph => Glyphs.OfKind(Kind);

    /// <summary>
    /// Gets the kind in lower case, as it reads inside a sentence: "applications", "folders", "links", "documents".
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The word.</returns>
    public static string Noun(ShortcutKind kind) => new GroupKindOption(kind).Title.ToLowerInvariant();

    /// <summary>
    /// Gets "a" or "an" and the kind's noun, as in "an applications group".
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The words.</returns>
    public static string Article(ShortcutKind kind)
    {
        string noun = Noun(kind);
        return ("aeiou".Contains(noun[0], StringComparison.Ordinal) ? "an " : "a ") + noun;
    }
}
