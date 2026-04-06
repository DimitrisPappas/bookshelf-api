namespace Bookshelf.Enums;

public enum OperationStatus
{
    Success = 0,
    NotFound,
    Duplicate,
    InvalidForeignKey,
    InvalidCast,
    Unauthorized,
    Forbidden,
    Failure
}