using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    abstract partial class Shipment
    {
        public string TrackingStatus { get; private set; } = "Ready";
        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }
        public string UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
                TrackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
            return TrackingStatus;
        }

        partial void OnTrackingStatusChanged(string newStatus);

    }
}
