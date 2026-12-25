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

    #region Requirement 6
    // 6 Update DeliveryCenter ●​ Keep: the Shipment array, AddShipment(), RemoveShipment(), and
    // both indexers — all reused from Assignment 02. Modify PrintAllShipments() to loop through the
    // array and simply call shipment.PrintShipment(); — no manual type-checking. That single call
    // resolving to a different method per object is dynamic binding. Figure 3 — Dynamic binding:
    // one call, resolved per object at runtime.
    public class DeliveryCenter
    {
        private const int Capacity = 20;
        private readonly Shipment[] _shipments = new Shipment[Capacity];
        private int _count;
    
        public DeliveryCenter(string centerName) => CenterName = centerName;
    
        public string CenterName { get; }
        public Driver? AssignedDriver { get; set; }
        public int Count => _count;
    
        public Shipment this[int index] => _shipments[index];
    
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                    if (_shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                throw new KeyNotFoundException($"No shipment with tracking code {trackingCode}.");
            }
        }
    
        public bool AddShipment(Shipment shipment)
        {
            if (_count >= Capacity) return false;
            _shipments[_count++] = shipment;
            return true;
        }
    
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode != trackingCode) continue;
                for (int j = i; j < _count - 1; j++) _shipments[j] = _shipments[j + 1];
                _shipments[--_count] = null!;
                return true;
            }
            return false;
        }
    
        // Dynamic binding: one call, resolved per object at runtime.
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" Delivery Center");
            Console.WriteLine("==========================================");
            if (AssignedDriver is not null)
                Console.WriteLine($" Driver : {AssignedDriver.FullName}");
            Console.WriteLine(" ------------------------------------------");
            for (int i = 0; i < _count; i++)
                _shipments[i].PrintShipment();
        }
    }
    #endregion

    #region Requirement 7
    // 7 Create DeliveryHelper A static class with one method: void PrintShipmentDetails(Shipment
    // shipment). It calls shipment.PrintShipment(); — whichever override matches the object's real
    // type runs automatically.
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment) => shipment.PrintShipment();
    }
    #endregion

    #region Requirement 8
    // 8 Sealed Class Create CompletedShipment, inheriting from Shipment, and mark the class sealed.
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
    #endregion

    #region Requirement 9
    // 9 Sealed Method In InternationalShipment, add a virtual GenerateCustomsReport(). In
    // PriorityInternationalShipment (inherits from InternationalShipment), override it and mark
    // that override sealed.
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }
    
        // The override is sealed: nothing below this class can change the report again.
        public sealed override string GenerateCustomsReport() => $"  customs report for {TrackingCode}: {CustomsFee:N2} to {DestinationCountry}";
    }
    #endregion

    #region Requirement 10
    // 10 Main() Checklist ☐ a. Create a Driver. ☐ b. Create a DeliveryCenter. ☐ c. Assign the
    // Driver to the DeliveryCenter. ☐ d. Create one StandardShipment. ☐ e. Create one
    // ExpressShipment. ☐ f. Create one InternationalShipment. ☐ g. Add all shipments to the
    // DeliveryCenter. ☐ h. Print all shipments using PrintAllShipments(). ☐ i. Call
    // DeliveryHelper.PrintShipmentDetails() for each shipment. ☐ j. Demonstrate both versions of
    // UpdateWeight(). ☐ k. Build a Shipment[] holding mixed types and print all of them in a loop.
    // ☐ l. Demonstrate the sealed class and sealed method (comments or code). Expected Output
    // ========================================== Delivery Center
    // ========================================== Driver : Ahmed Mohamed
    // ------------------------------------------ Standard Shipment Tracking Code : SH001
    // Description : Laptop Weight : 3 KG Delivery Fee : 80 EGP Estimated Cost: 95 EGP
    // ------------------------------------------ Express Shipment Tracking Code : SH002 Description
    // : Mobile Phone Weight : 2 KG Delivery Fee : 60 EGP Extra Fee : 30 EGP Estimated Cost: 100 EGP
    // ------------------------------------------ International Shipment Tracking Code : SH003
    // Description : Television Weight : 8 KG Delivery Fee : 120 EGP Destination Country : Germany
    // Customs Fee : 100 EGP Estimated Cost : 260 EGP ==========================================
    // Printing Using DeliveryHelper... Standard Shipment Printed Successfully. Express Shipment
    // Printed Successfully. International Shipment Printed Successfully.
    // ========================================== Updating Weight... Original Weight : 3 KG Updated
    // Weight : 5 KG Updated Weight After Packing : 5.5 KG
    // ========================================== Printing Using Shipment[]... Standard Shipment...
    // Express Shipment... International Shipment... ==========================================
    static void Main(string[] args)
    {
        var driver = new Driver(7, "Ahmed Mohamed", "01000000000");
        var center = new DeliveryCenter("Alexandria Center") { AssignedDriver = driver };
    
        var standard = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Alexandria", "Corniche", 12));
        var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 8), 20m);
        var international = new InternationalShipment("SH003", "Spare parts", 4m, 100m, new DeliveryAddress("Dubai", "Sheikh Zayed Rd", 5), "UAE", 150m);
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);
    
        center.PrintAllShipments();
    
        Console.WriteLine("\nHelper on each shipment:");
        for (int i = 0; i < center.Count; i++)
            DeliveryHelper.PrintShipmentDetails(center[i]);
    
        Console.WriteLine("\nUpdateWeight, both overloads:");
        standard.UpdateWeight(4m);
        Console.WriteLine($"  after UpdateWeight(4): {standard.Weight} kg");
        standard.UpdateWeight(4m, 1.5m);
        Console.WriteLine($"  after UpdateWeight(4, 1.5): {standard.Weight} kg");
    
        Console.WriteLine("\nMixed array, dynamic binding:");
        Shipment[] mixed = { standard, express, international, new CompletedShipment("SH004", "Documents", 0.5m, 20m, new DeliveryAddress("Giza", "Dokki", 3)) };
        foreach (Shipment shipment in mixed)
            shipment.PrintShipment();
    
        Console.WriteLine("\nSealed method:");
        var priority = new PriorityInternationalShipment("SH005", "Medical supplies", 2m, 90m, new DeliveryAddress("Riyadh", "Olaya", 9), "KSA", 200m);
        Console.WriteLine(priority.GenerateCustomsReport());
    
        Console.WriteLine("\nCosts per type:");
        ShowCosts();
    }
    #endregion

}
