using Appointment.Service.DTOs;

namespace Appointment.Service.Implementations
{
    public static class GeoMath
    {
        private const double EarthRadiusKm = 6371.0088;

        /// <summary>İki nokta arasındaki kuş uçuşu mesafe (Haversine), km.</summary>
        public static double DistanceKm(double lat1, double lng1, double lat2, double lng2)
        {
            static double Rad(double deg) => deg * Math.PI / 180.0;
            var dLat = Rad(lat2 - lat1);
            var dLng = Rad(lng2 - lng1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                  + Math.Cos(Rad(lat1)) * Math.Cos(Rad(lat2)) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            return 2 * EarthRadiusKm * Math.Asin(Math.Min(1, Math.Sqrt(a)));
        }

        /// <summary>Verilen yarıçapı kapsayan enlem/boylam kutusu.</summary>
        public static (double MinLat, double MaxLat, double MinLng, double MaxLng) BoundingBox(double lat, double lng, double radiusKm)
        {
            var dLat = radiusKm / 111.0;
            var cos = Math.Max(0.01, Math.Cos(lat * Math.PI / 180.0));
            var dLng = radiusKm / (111.0 * cos);
            return (lat - dLat, lat + dLat, lng - dLng, lng + dLng);
        }

        public static void FillDistances(IEnumerable<BusinessSummaryDto> businesses, double lat, double lng)
        {
            foreach (var b in businesses)
                if (b.Latitude.HasValue && b.Longitude.HasValue)
                    b.DistanceKm = Math.Round(DistanceKm(lat, lng, b.Latitude.Value, b.Longitude.Value), 2);
        }
    }
}
