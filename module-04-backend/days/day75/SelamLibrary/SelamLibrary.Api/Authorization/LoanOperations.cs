using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace SelamLibrary.Api.Authorization;

public static class LoanOperations
{
    public static readonly OperationAuthorizationRequirement Read =
        new() { Name = nameof(Read) };

    public static readonly OperationAuthorizationRequirement Cancel =
        new() { Name = nameof(Cancel) };

    public static readonly OperationAuthorizationRequirement Approve =
        new() { Name = nameof(Approve) };

    public static readonly OperationAuthorizationRequirement Checkout =
        new() { Name = nameof(Checkout) };

    public static readonly OperationAuthorizationRequirement Return =
        new() { Name = nameof(Return) };
}