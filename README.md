# Mot
A C# Wrapper around the DVSA MOT History API. https://documentation.history.mot.api.gov.uk/

## Installation

To install the package, use the following command:

```sh
dotnet add package Pandorax.Mot
```

## Usage

To use the MOT History API in your application, you need to register the services in your `IServiceCollection`. You can do this in your `Startup.cs` or `Program.cs` file:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pandorax.Mot.DependencyInjection;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddMotHistoryApi()
                .ConfigureMotHistoryOptions(options =>
                {
                    options.ApiKey = "your-api-key";
                    options.ClientId = "your-client-id";
                    options.ClientSecret = "your-client-secret";
                    options.TokenUrl = "your-token-url";
                    // Optional. Defaults to https://tapi.dvsa.gov.uk/.default.
                    options.Scope = "https://tapi.dvsa.gov.uk/.default";
                });
    }
}
```

The client sends both security values required by the MOT History API:

- `Authorization: Bearer {token}` acquired with OAuth client credentials.
- `X-API-Key: {apiKey}` from the configured API key.

## Services

The main service provided by this library is `IMotHistoryService`. You can use it to fetch MOT history data:

```csharp
using Pandorax.Mot.Models;
using Pandorax.Mot.Services;

public class MotHistoryConsumer
{
    private readonly IMotHistoryService _motHistoryService;

    public MotHistoryConsumer(IMotHistoryService motHistoryService)
    {
        _motHistoryService = motHistoryService;
    }

    public async Task GetMotHistory(string registration)
    {
        var result = await _motHistoryService.GetVehicleByRegistrationAsync(registration);
        // Handle the result
    }

    public async Task GetMotHistoryByVin(string vin)
    {
        var result = await _motHistoryService.GetVehicleByVinAsync(vin);
        // Handle the result
    }

    public async Task GetBulkDownload()
    {
        var result = await _motHistoryService.GetBulkDownloadAsync();
        // Handle the result
    }

    public async Task RenewCredentials(string apiKey, string email)
    {
        var result = await _motHistoryService.RenewCredentialsAsync(new()
        {
            AwsApiKeyValue = apiKey,
            Email = email,
        });

        // Handle the result
    }
}
