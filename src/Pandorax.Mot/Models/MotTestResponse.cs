using System.Text.Json.Serialization;
using Pandorax.Mot.Serialization.Converters;

namespace Pandorax.Mot.Models;

/// <summary>
/// Represents one MOT or annual test result returned by the MOT History API.
/// </summary>
/// <remarks>
/// The API returns source-specific test shapes for DVSA, DVA NI, and CVS data.
/// </remarks>
[JsonConverter(typeof(MotTestResponseConverter))]
public sealed class MotTestResponse
{
    private MotTestResponse(DVSAMotTest? dvsa, DVANIMotTest? dvani, CVSMotTest? cvs)
    {
        Dvsa = dvsa;
        Dvani = dvani;
        Cvs = cvs;
    }

    /// <summary>
    /// The DVSA test result when the data source is DVSA.
    /// </summary>
    public DVSAMotTest? Dvsa { get; }

    /// <summary>
    /// The DVA NI test result when the data source is DVA NI.
    /// </summary>
    public DVANIMotTest? Dvani { get; }

    /// <summary>
    /// The CVS test result when the data source is CVS.
    /// </summary>
    public CVSMotTest? Cvs { get; }

    /// <summary>
    /// Whether this result contains DVSA test data.
    /// </summary>
    public bool IsDvsa => Dvsa is not null;

    /// <summary>
    /// Whether this result contains DVA NI test data.
    /// </summary>
    public bool IsDvani => Dvani is not null;

    /// <summary>
    /// Whether this result contains CVS test data.
    /// </summary>
    public bool IsCvs => Cvs is not null;

    /// <summary>
    /// Creates a MOT test response from DVSA test data.
    /// </summary>
    /// <param name="test">The DVSA test data.</param>
    /// <returns>A MOT test response containing DVSA test data.</returns>
    public static MotTestResponse FromDvsa(DVSAMotTest test)
    {
        return new MotTestResponse(test, null, null);
    }

    /// <summary>
    /// Creates a MOT test response from DVA NI test data.
    /// </summary>
    /// <param name="test">The DVA NI test data.</param>
    /// <returns>A MOT test response containing DVA NI test data.</returns>
    public static MotTestResponse FromDvani(DVANIMotTest test)
    {
        return new MotTestResponse(null, test, null);
    }

    /// <summary>
    /// Creates a MOT test response from CVS test data.
    /// </summary>
    /// <param name="test">The CVS test data.</param>
    /// <returns>A MOT test response containing CVS test data.</returns>
    public static MotTestResponse FromCvs(CVSMotTest test)
    {
        return new MotTestResponse(null, null, test);
    }
}
