using Bookshelf.Enums;

namespace Bookshelf.Wrapper;

public class OperationResult<T>
{
    public OperationStatus Status { get; set; }
    public T? Result { get; set; }

    public OperationResult()
    {
    }

    public OperationResult(OperationStatus status, T? result)
    {
        Status = status;
        Result = result;
    }
}