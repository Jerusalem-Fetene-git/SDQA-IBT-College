
namespace SelamLibrary.Api.Common;

public static class Errors
{
    public static readonly Error ValidationFailed = new(
        "VALIDATION_FAILED",
        "One or more validation errors occurred.",
        StatusCodes.Status400BadRequest);

    public static readonly Error InvalidCredentials = new(
        "INVALID_CREDENTIALS",
        "Invalid phone or password.",
        StatusCodes.Status401Unauthorized);

    public static readonly Error InvalidRefreshToken = new(
        "INVALID_REFRESH_TOKEN",
        "The refresh token is invalid or expired.",
        StatusCodes.Status401Unauthorized);

    public static readonly Error Unauthorized = new(
        "UNAUTHORIZED",
        "Authentication is required.",
        StatusCodes.Status401Unauthorized);

    public static readonly Error NotYourLoan = new(
        "NOT_YOUR_LOAN",
        "You are not permitted to access or modify this loan.",
        StatusCodes.Status403Forbidden);

    public static readonly Error Forbidden = new(
        "FORBIDDEN",
        "You do not have permission to perform this action.",
        StatusCodes.Status403Forbidden);

    public static readonly Error BookNotFound = new(
        "BOOK_NOT_FOUND",
        "The requested book was not found.",
        StatusCodes.Status404NotFound);

    public static readonly Error BranchNotFound = new(
        "BRANCH_NOT_FOUND",
        "The requested branch was not found.",
        StatusCodes.Status404NotFound);

    public static readonly Error LoanNotFound = new(
        "LOAN_NOT_FOUND",
        "The requested loan was not found.",
        StatusCodes.Status404NotFound);

    public static readonly Error PhoneAlreadyRegistered = new(
        "PHONE_ALREADY_REGISTERED",
        "An account with this phone number already exists.",
        StatusCodes.Status409Conflict);

    public static readonly Error DuplicateIsbn = new(
        "DUPLICATE_ISBN",
        "A book with this ISBN already exists in this branch.",
        StatusCodes.Status409Conflict);

    public static readonly Error NoCopiesAvailable = new(
        "NO_COPIES_AVAILABLE",
        "All copies of this book are currently loaned out.",
        StatusCodes.Status409Conflict);

    public static readonly Error ActiveLoanLimitReached = new(
        "ACTIVE_LOAN_LIMIT_REACHED",
        "You have reached the maximum of 3 active loans.",
        StatusCodes.Status400BadRequest);

    public static readonly Error AlreadyApproved = new(
        "ALREADY_APPROVED",
        "This loan has already been approved.",
        StatusCodes.Status409Conflict);

    public static readonly Error AlreadyCheckedOut = new(
        "ALREADY_CHECKED_OUT",
        "This loan has already been checked out.",
        StatusCodes.Status409Conflict);

    public static readonly Error AlreadyReturned = new(
        "ALREADY_RETURNED",
        "This loan has already been returned.",
        StatusCodes.Status409Conflict);

    public static readonly Error AlreadyCancelled = new(
        "ALREADY_CANCELLED",
        "This loan has already been cancelled.",
        StatusCodes.Status409Conflict);

    public static readonly Error IllegalTransition = new(
        "ILLEGAL_TRANSITION",
        "That status transition is not permitted from the current loan state.",
        StatusCodes.Status409Conflict);

    public static readonly Error RateLimited = new(
        "RATE_LIMITED",
        "Too many requests. Please retry later.",
        StatusCodes.Status429TooManyRequests);

    public static readonly Error NotificationFailed = new(
        "NOTIFICATION_FAILED",
        "Notification delivery failed.",
        StatusCodes.Status502BadGateway);
}
