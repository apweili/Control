using Models;
using Models.Extensions;

namespace Domain;

public class DeviceOperationDispatcher
{
    private bool _isUsingOperationContainer;
    private IList<IDeviceOperation> HandlingDeviceOperations { get; } = new List<IDeviceOperation>();

    private async Task<bool> TryExecuteAsync(
        OperationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!TryRequestOperation(request, out var deviceOperation)) return false;

#pragma warning disable CS8604 // Possible null reference argument.
        var finishIndicator = CreateCancellationToken(deviceOperation);
#pragma warning restore CS8604 // Possible null reference argument.
        try
        {
            var task = deviceOperation.ExecuteAsync(cancellationToken);
            _ = task.ContinueWith(x => { finishIndicator.Cancel(); }, CancellationToken.None);
            var operationResult = await task;
        }
        catch (OperationCanceledException)
        {
        }
        catch (AggregateException aggregateException)
        {
        }

        return true;
    }

    private bool TryRequestOperation(OperationRequest request, out IDeviceOperation? deviceOperation)
    {
        if (_isUsingOperationContainer)
        {
            deviceOperation = null;
            return false;
        }

        var operation = CreateDeviceOperation(request);
        if (TryAddOperation(operation))
        {
            deviceOperation = operation;
            return true;
        }

        deviceOperation = null;
        return false;
    }

    private bool TryAddOperation(IDeviceOperation deviceOperation)
    {
        if (Interlocked.CompareExchange(ref _isUsingOperationContainer, true, false)) return false;

        try
        {
            var currentReferencingDeviceComponents = HandlingDeviceOperations
                .SelectMany(x => x.ReferencingDeviceComponents.SelectMany(s => s.GetAllReferencingDeviceComponents()))
                .Distinct();
            if (currentReferencingDeviceComponents.Any(d => deviceOperation.ReferencingDeviceComponents.Contains(d)))
            {
                return false;
            }

            HandlingDeviceOperations.Add(deviceOperation);
            return true;
        }
        finally
        {
            _isUsingOperationContainer = false;
        }
    }

    private bool TryRemoveOperation(IDeviceOperation deviceOperation)
    {
        while (Interlocked.CompareExchange(ref _isUsingOperationContainer, true, false)) ;
        try
        {
            return HandlingDeviceOperations.Remove(deviceOperation);
        }
        finally
        {
            _isUsingOperationContainer = false;
        }
    }

    private static IDeviceOperation CreateDeviceOperation(OperationRequest request)
    {
        return new DeviceOperation();
    }

    private CancellationTokenSource CreateCancellationToken(IDeviceOperation deviceOperation)
    {
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Token.Register(() => { TryRemoveOperation(deviceOperation); });

        return cancellationTokenSource;
    }
}