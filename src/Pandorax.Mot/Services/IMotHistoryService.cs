using Pandorax.Mot.Core;
using Pandorax.Mot.Models;

namespace Pandorax.Mot.Services;

/// <summary>
/// Provides methods for calling the MOT History API.
/// </summary>
public interface IMotHistoryService
{
    /// <summary>
    /// Gets MOT history or newly registered vehicle data by registration number.
    /// </summary>
    /// <param name="registration">The vehicle registration number.</param>
    /// <param name="cancellationToken">A token used to cancel the request.</param>
    /// <returns>The vehicle lookup response and HTTP metadata returned by the API.</returns>
    Task<MotHistoryResponse<VehicleLookupResponse>> GetVehicleByRegistrationAsync(
        string registration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets MOT history or newly registered vehicle data by vehicle identification number.
    /// </summary>
    /// <param name="vin">The vehicle identification number.</param>
    /// <param name="cancellationToken">A token used to cancel the request.</param>
    /// <returns>The vehicle lookup response and HTTP metadata returned by the API.</returns>
    Task<MotHistoryResponse<VehicleLookupResponse>> GetVehicleByVinAsync(
        string vin,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets file details for MOT History bulk download data.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the request.</param>
    /// <returns>The bulk download file details and HTTP metadata returned by the API.</returns>
    Task<MotHistoryResponse<BulkDownloadResponse>> GetBulkDownloadAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests a new OAuth client secret for the configured MOT History API account.
    /// </summary>
    /// <param name="request">The credential renewal request body.</param>
    /// <param name="cancellationToken">A token used to cancel the request.</param>
    /// <returns>The renewed credential response and HTTP metadata returned by the API.</returns>
    Task<MotHistoryResponse<RenewCredentialsResponse>> RenewCredentialsAsync(
        RenewCredentialsRequest request,
        CancellationToken cancellationToken = default);
}
