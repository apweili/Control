namespace Models;

public interface IDeviceComponent : IEquatable<IDeviceComponent>
{
    string Id { get; }
    string Name { get; }
    IDeviceComponent? Parent { get; }
    IDeviceComponent[] RelatedComponents { get; }
}