using Pandorax.Mot.Core;
using Pandorax.Mot.Models;
using Pandorax.Mot.Utilities;

namespace Pandorax.Mot.Services;

/// <summary>
/// Default implementation of <see cref="IMotHistoryService"/>.
/// </summary>
public class MotHistoryService(MotHistoryHttpClient httpClient) : IMotHistoryService
{
    private readonly MotHistoryHttpClient _httpClient = httpClient;

    /// <inheritdoc />
    public async Task<MotHistoryResponse<VehicleLookupResponse>> GetVehicleByRegistrationAsync(
        string registration,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetAsync<VehicleLookupResponse>(
            ApiRoutes.MotHistory.VehicleByRegistration(registration),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<MotHistoryResponse<VehicleLookupResponse>> GetVehicleByVinAsync(
        string vin,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetAsync<VehicleLookupResponse>(
            ApiRoutes.MotHistory.VehicleByVin(vin),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<MotHistoryResponse<BulkDownloadResponse>> GetBulkDownloadAsync(
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetAsync<BulkDownloadResponse>(
            ApiRoutes.MotHistory.BulkDownload(),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<MotHistoryResponse<RenewCredentialsResponse>> RenewCredentialsAsync(
        RenewCredentialsRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.PutAsync<RenewCredentialsRequest, RenewCredentialsResponse>(
            ApiRoutes.MotHistory.Credentials(),
            request,
            cancellationToken);
    }
}
