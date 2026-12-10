using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal partial class Shipments
    {
        public string TrackingStatus { get; set; } = "Pending";

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
