using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

public static class MenuOperations
{
    public static readonly OperationAuthorizationRequirement Create = new()
    {
        Name = nameof(Create)
    };

    public static readonly OperationAuthorizationRequirement Update = new()
    {
        Name = nameof(Update)
    };
}