namespace DeliveryApp.Core.Domain.Model.CourierAggregate;

public class Transport
{
    public int Id { get; init; }
    public string Name { get; init; }
    public int Speed { get; init; }

    private Transport()
    {
        
    }

    private Transport(int id, string name, int speed)
    {
        Id = id;
        Name = name;
        Speed = speed;
    }

    public Transport FromName(string name)
    {
        throw new NotImplementedException();
    }

    public Transport FromId(int id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Transport> List()
    {
        throw new NotImplementedException();
    }
    
    
}