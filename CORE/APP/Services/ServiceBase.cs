using System.Globalization;
using CORE.APP.Model;

namespace CORE.APP.Services;

public abstract class ServiceBase
{
    private CultureInfo _cultureInfo;

    protected CultureInfo CultureInfo
    {
        get
        {
            // Return the current culture info.
            return _cultureInfo;
        }
        set
        {
            // Update the backing field with the new culture info.
            _cultureInfo = value;

            // Apply the new culture to the current thread for formatting (e.g., numbers, dates).
            Thread.CurrentThread.CurrentCulture = _cultureInfo;

            // Apply the new culture to the current thread for UI localization (e.g., resource lookups).
            Thread.CurrentThread.CurrentUICulture = _cultureInfo;
        }
    }
    protected ServiceBase()
    {
        // Set the default culture to English (United States), "tr-TR" parameter can be used for Turkish
        CultureInfo = new CultureInfo("en-US");
    }

    /// <summary>
    /// Creates a success <see cref="CommandResponse"/> with message and entity ID.
    /// </summary>
    /// <param name="message">The success message.</param>
    /// <param name="id">The entity ID associated with the success command response.</param>
    /// <returns>A success <see cref="CommandResponse"/>.</returns>
    protected CommandResponse Success(string message, int id) => new CommandResponse(true, message, id);

    /// <summary>
    /// Creates an error <see cref="CommandResponse"/> with message.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <returns>An error <see cref="CommandResponse"/>.</returns>
    protected CommandResponse Error(string message) => new CommandResponse(false, message);

}