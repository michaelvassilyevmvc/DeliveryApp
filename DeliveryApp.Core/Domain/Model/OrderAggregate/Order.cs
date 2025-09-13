using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.Model.SharedKernel;

namespace DeliveryApp.Core.Domain.Model.OrderAggregate;

public sealed class Order
{
    public Guid Id { get; init; }
    public Guid CourierId { get; init; }
    public Location Location { get; init; }

    private Order()
    {
        
    }

    private Order(Guid id,  Location location)
    {
        Id = id;
        Location = location;
    }

    public static Order Create(Guid orderId, Location location)
    {
        return new Order(orderId, location);
    }

    public void Complete()
    {
        
    }

    public void Assigne(Courier courier)
    {
        
    }

}