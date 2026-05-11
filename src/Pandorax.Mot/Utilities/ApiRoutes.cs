namespace Pandorax.Mot.Utilities;

internal static class ApiRoutes
{
    public static class MotHistory
    {
        public static string VehicleByRegistration(string vehicleRegistration)
        {
            return $"v1/trade/vehicles/registration/{Uri.EscapeDataString(vehicleRegistration)}";
        }

        public static string VehicleByVin(string vin)
        {
            return $"v1/trade/vehicles/vin/{Uri.EscapeDataString(vin)}";
        }

        public static string BulkDownload()
        {
            return "v1/trade/vehicles/bulk-download";
        }

        public static string Credentials()
        {
            return "v1/trade/credentials";
        }
    }
}
