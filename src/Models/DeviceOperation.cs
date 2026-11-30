namespace Models;

public class DeviceOperation : IDeviceOperation
{
    public IEnumerable<IDeviceComponent> ReferencingDeviceComponents { get; }
    public Task<OperationResult> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}