using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Enigma.Launchpad.Desktop.ViewModels.Dialogs;

/// <summary>
/// A form whose fields show their own errors: an editor bound to a property learns here why its text is refused.
/// </summary>
/// <remarks>
/// Only the errors the user should see are given, which are those of the fields already edited. Whether the form can be
/// confirmed is another question, which each form answers itself.
/// </remarks>
public abstract class FormViewModel : ObservableObject, INotifyDataErrorInfo
{
    /// <inheritdoc />
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    /// <summary>
    /// Gets a value indicating whether a field shows an error. A form can be refused without one: a new form is, until
    /// its fields have been filled in.
    /// </summary>
    public bool HasErrors => VisibleErrors.Any(shown => shown.Error is not null);

    /// <summary>
    /// Gets each field that can show an error, by the name of its property, with the error it shows now, if any.
    /// </summary>
    protected abstract IEnumerable<(string Field, string? Error)> VisibleErrors { get; }

    /// <summary>
    /// Gets the errors a field shows.
    /// </summary>
    /// <param name="propertyName">The field's property; null or empty for those of the whole form.</param>
    /// <returns>The errors, as text.</returns>
    public IEnumerable GetErrors(string? propertyName)
        => VisibleErrors
            .Where(shown => (shown.Error is not null) && (string.IsNullOrEmpty(propertyName) || (shown.Field == propertyName)))
            .Select(shown => shown.Error)
            .ToArray();

    /// <summary>
    /// Announces that the error a field shows may have changed.
    /// </summary>
    /// <param name="errorProperty">The property holding the error shown.</param>
    /// <param name="field">The field's property.</param>
    protected void OnVisibleErrorChanged(string errorProperty, string field)
    {
        OnPropertyChanged(errorProperty);
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(field));
    }
}
