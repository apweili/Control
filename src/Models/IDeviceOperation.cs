namespace Models;

public interface IDeviceOperation
{
    IEnumerable<IDeviceComponent> ReferencingDeviceComponents { get; }
    Task<OperationResult> ExecuteAsync(CancellationToken cancellationToken = default);
}