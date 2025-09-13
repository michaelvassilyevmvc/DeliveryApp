namespace DeliveryApp.Core.Domain.Model.CourierAggregate;

public class CourierStatus
{
    public int Id { get; set; }
    public string Name { get; set; }

    private void Status()
    {
    }

    private void Status(string name)
    {
    }

    public CourierStatus FromName(string name)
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