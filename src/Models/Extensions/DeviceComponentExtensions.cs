namespace Models.Extensions;

public static class DeviceComponentExtensions
{
    public static IEnumerable<IDeviceComponent> GetAllReferencingDeviceComponents(this IDeviceComponent source)
    {
        yield return source;
        var parent = source.Parent;
        while (parent != null)
        {
            yield return parent;
            parent = parent.Parent;
        }
    }
}