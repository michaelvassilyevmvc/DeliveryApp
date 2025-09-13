using CSharpFunctionalExtensions;

namespace DeliveryApp.Core.Domain.Model.SharedKernel;

public sealed class Location: ValueObject
{
    public int X { get; init; }
    public int Y { get; init; }

    private Location()
    {
        
    }

    private Location(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Location Create(int x, int y)
    {
        return new Location(x, y);
    }

    public void DistanceTo(Location targetLocation)
    {
        
    }
    
    public static Location operator -(Location a, Location b)
    {
        return new Location(a.X - b.X, a.Y - b.Y);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        throw new NotImplementedException();
    }
}