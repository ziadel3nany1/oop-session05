using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    abstract partial class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public static int TotalShipmentsCreated;
        public DeliveryAddress Destination { get; set; }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("\nShipment System Initialized\n");
        }

        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        protected Shipment(string trackingCode)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            Description = " Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();
            TotalShipmentsCreated++;
        }
        protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street, buildingNumber);
            TotalShipmentsCreated++;
        }
        protected Shipment(Shipment original)
        {
            trackingCode = original.trackingCode;
            Description = original.Description;
            Weight = original.Weight;
            DeliveryFee = original.DeliveryFee;
            Destination = original.Destination;
            TrackingStatus = original.TrackingStatus;

            TotalShipmentsCreated++;
        }
        public abstract decimal EstimateCost();
        public abstract void PrintShipment();
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight > 0)
            {
                weight = newWeight + extraPackingWeight;
            }
        }
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
            return deliveryFee;
        }
        public abstract Shipment CopyShipment();
        
        public Shipment ShallowCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            return copy;
        }

        public Shipment DeepCopy()
        {
            Shipment copy = CopyShipment();
            copy.Destination = new DeliveryAddress(Destination.City,Destination.Street,Destination.BuildingNumber);
            copy.Weight = Weight;
            copy.DeliveryFee = DeliveryFee;
            copy.Description = Description;
            return copy;
        }
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }


    }
}
