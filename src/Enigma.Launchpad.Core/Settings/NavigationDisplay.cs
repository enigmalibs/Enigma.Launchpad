namespace Enigma.Launchpad.Core.Settings;

/// <summary>
/// How the navigation bar shows its entries.
/// </summary>
public enum NavigationDisplay
{
    /// <summary>Small icons, with the names as tooltips.</summary>
    SmallIcon,

    /// <summary>Small icons, each with its name beside it.</summary>
    SmallIconAndTitle,

    /// <summary>Large icons, with the names as tooltips.</summary>
    LargeIcon,

    /// <summary>Large icons, each with its name below it.</summary>
    LargeIconAndTitle,
}
