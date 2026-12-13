using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                return "Shipment is null.";

            string shipmentType = shipment.GetType().Name
                .Replace("Shipment", "");

            return $"{shipment.TrackingCode} | " +
                   $"{shipmentType} | " +
                   $"{shipment.Weight} KG | " +
                   $"{shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
                return false;

            return string.Equals(
                shipment.GetTrackingStatus(),
                "Delivered",
                StringComparison.OrdinalIgnoreCase
            );
        }
    }
}
