using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pandorax.Mot.Options;

namespace Pandorax.Mot.DependencyInjection;

/// <summary>
/// Provides configuration methods for MOT History API services.
/// </summary>
public class MotHistoryApplicationBuilder(IServiceCollection services)
{
    private readonly IServiceCollection _services = services;

    /// <summary>
    /// Configures MOT History API options using a delegate.
    /// </summary>
    /// <param name="options">The delegate used to configure the options.</param>
    /// <returns>The same builder so that calls can be chained.</returns>
    public MotHistoryApplicationBuilder ConfigureMotHistoryOptions(Action<MotHistoryOptions> options)
    {
        _services.Configure(options);

        return this;
    }

    /// <summary>
    /// Configures MOT History API options from a configuration section.
    /// </summary>
    /// <param name="configurationSection">The configuration section containing MOT History API options.</param>
    /// <returns>The same builder so that calls can be chained.</returns>
    public MotHistoryApplicationBuilder ConfigureMotHistoryOptions(IConfiguration configurationSection)
    {
        _services.Configure<MotHistoryOptions>(configurationSection);

        return this;
    }
}
