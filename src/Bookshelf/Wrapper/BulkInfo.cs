using Bookshelf.Enums;

namespace Bookshelf.Wrapper;

public class BulkInfo
{
    public BulkStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public BulkInfo()
    {
    }

    public BulkInfo(BulkStatus status, DateTime createdAt)
    {
        Status = status;
        CreatedAt = createdAt;
    }
}