namespace GN50_C_OOP03;

// Shape required by the instructor's recording: one repository per assignment, each numbered
// requirement inside a #region with the requirement text from the sheet above it.
internal class Program
{
    #region Requirement 1
    // 1 Update the Shipment Class Keep every member from Assignment 02, then make two members
    // polymorphic: Member Change EstimatedCost Convert to a virtual property so each derived class
    // can calculate its own cost. PrintShipment() Convert to a virtual method. Every child class
    // will override it. Method Overloading — add two versions of the weight-update method: #
    // Behavior 1 Updates the shipment weight. 2 Updates the shipment weight after adding the extra
    // packing weight.
    public class Shipment
    {
        private string _trackingCode = string.Empty;
        private string _description = string.Empty;
        private decimal _weight;
        private decimal _deliveryFee;
    
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode)) throw new ArgumentException("Tracking code cannot be empty.");
            if (weight <= 0) throw new ArgumentException("Weight must be greater than zero.");
            if (deliveryFee < 0) throw new ArgumentException("Delivery fee cannot be negative.");
            _trackingCode = trackingCode;
            _description = description ?? string.Empty;
            _weight = weight;
            _deliveryFee = deliveryFee;
            Destination = destination;
        }
    
        public string TrackingCode => _trackingCode;
        public string Description => _description;
        public decimal Weight => _weight;
        public decimal DeliveryFee => _deliveryFee;
        public DeliveryAddress Destination { get; }
    
        public virtual decimal EstimatedCost => _deliveryFee + (_weight * 5);
    
        public virtual void PrintShipment()
        {
            Console.WriteLine($"  {TrackingCode} | {Description} | {_weight} kg | fee {_deliveryFee:N2} | cost {EstimatedCost:N2}");
        }
    
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight <= 0) throw new ArgumentException("Weight must be greater than zero.");
            _weight = newWeight;
        }
    
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            UpdateWeight(newWeight + extraPackingWeight);
        }
    
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee >= 0) _deliveryFee = newFee;
        }
    }
    #endregion

    #region Requirement 2
    // 2 Constructor Chaining Every derived class calls the base Shipment constructor with base(...)
    // instead of repeating its initialization code. Derived Class Must chain to StandardShipment
    // base(...) → Shipment ExpressShipment base(...) → Shipment InternationalShipment base(...) →
    // Shipment Figure 1 — Class hierarchy: inheritance, and where the sealed class/method sit.
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
    
    public class ExpressShipment : Shipment
    {
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0) throw new ArgumentException("Extra fee cannot be negative.");
            ExtraFee = extraFee;
        }
    
        public decimal ExtraFee { get; }
    }
    
    public class InternationalShipment : Shipment
    {
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry)) throw new ArgumentException("Destination country cannot be empty.");
            if (customsFee < 0) throw new ArgumentException("Customs fee cannot be negative.");
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
    
        public string DestinationCountry { get; }
        public decimal CustomsFee { get; }

        public virtual string GenerateCustomsReport() => $"  customs report for {TrackingCode}: {CustomsFee:N2} to {DestinationCountry}";
    }
    #endregion

    #region Requirement 3
    // 3 Override EstimatedCost Class Formula StandardShipment uses the inherited calculation,
    // unmodified ExpressShipment DeliveryFee + (Weight × 5) + ExtraFee InternationalShipment
    // DeliveryFee + (Weight × 5) + CustomsFee
    // The three overrides live in the classes declared above. This method puts them side by side.
    public static void ShowCosts()
    {
        var standard = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Alexandria", "Corniche", 12));
        var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 8), 20m);
        var international = new InternationalShipment("SH003", "Spare parts", 4m, 100m, new DeliveryAddress("Dubai", "Sheikh Zayed Rd", 5), "UAE", 150m);
        Console.WriteLine($"  standard {standard.EstimatedCost:N2} | express {express.EstimatedCost:N2} | international {international.EstimatedCost:N2}");
    }
    #endregion

    #region Requirement 4
    // 4 Override PrintShipment() Every derived class overrides PrintShipment(). Base fields are
    // inherited; each row below is additional to the base set. Field Standard Express International
    // Tracking / Description / Weight / Delivery ✓ ✓ ✓ Fee Estimated Cost ✓ ✓ ✓ Extra Fee — ✓ —
    // Destination Country — — ✓ Customs Fee — — ✓
    public static void ShowPrinting()
    {
        Shipment[] mixed =
        {
            new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Alexandria", "Corniche", 12)),
            new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 8), 20m),
            new InternationalShipment("SH003", "Spare parts", 4m, 100m, new DeliveryAddress("Dubai", "Sheikh Zayed Rd", 5), "UAE", 150m)
        };
        foreach (Shipment shipment in mixed)
            shipment.PrintShipment();
    }
    #endregion

    #region Requirement 5
    // 5 Class Relationships Aggregation — create a Driver class (DriverId, FullName, PhoneNumber),
    // then add a Driver property to DeliveryCenter. The driver must be able to exist independently
    // of the delivery center. Composition — every Shipment owns exactly one DeliveryAddress. It
    // cannot outlive its shipment. Figure 2 — Aggregation (Driver) vs. Composition
    // (DeliveryAddress).
    // Composition: a shipment owns exactly one DeliveryAddress.
    public class DeliveryAddress
    {
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
    
        public string City { get; }
        public string Street { get; }
        public int BuildingNumber { get; }
    
        public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";
    }
    
    // Aggregation: the driver exists independently of the center.
    public class Driver
    {
        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    
        public int DriverId { get; }
        public string FullName { get; }
        public string PhoneNumber { get; }
    }
    #endregion

    static void Main(string[] args)
    {
    }
}
