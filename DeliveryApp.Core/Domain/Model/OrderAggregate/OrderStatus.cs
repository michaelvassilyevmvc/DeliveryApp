using DeliveryApp.Core.Domain.Model.CourierAggregate;

namespace DeliveryApp.Core.Domain.Model.OrderAggregate;

public sealed class OrderStatus
{
    public int Id { get; init; }
    public string Name { get; init; }

    private void Status()
    {
    }

    private void Status(string name)
    {
    }

    public OrderStatus FromName(string name)
    {
        throw new NotImplementedException();
    }

    public Transport FromId(int id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<CourierStatus> List()
    {
        throw new NotImplementedException();
    }
}