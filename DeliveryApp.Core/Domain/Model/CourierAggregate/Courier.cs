using DeliveryApp.Core.Domain.Model.SharedKernel;

namespace DeliveryApp.Core.Domain.Model.CourierAggregate;

public class Courier
{
    public Guid Id { get; init; }
    public string Name { get; init; } 
    public Transport Transport { get; init; }
    public Location Location { get; init; }
    public CourierStatus CourierStatus { get; init; }
    
    private Courier(){}

    private Courier(string name, Transport Transport)
    {
        Name = name;
        Transport = Transport;
    }

    public static Courier Create(string name, Transport transport)
    {
        return new Courier(name, transport);
    }

    public void Move(Location location)
    {
        
    }

    public void SetFree()
    {
        
    }

    public void SetBusy()
    {
        
    }

    public double CalculateTimeToPoint(Location targetLocation)
    {
        return -1;
    }
}