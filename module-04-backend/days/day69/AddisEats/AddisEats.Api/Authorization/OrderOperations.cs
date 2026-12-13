using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

public static class OrderOperations
{
    public static readonly OperationAuthorizationRequirement Read = new()
    {
        Name = nameof(Read)
    };

    public static readonly OperationAuthorizationRequirement Cancel = new()
    {
        Name = nameof(Cancel)
    };

    public static readonly OperationAuthorizationRequirement UpdateStatus = new()
    {
        Name = nameof(UpdateStatus)
    };

    public static readonly OperationAuthorizationRequirement ViewPayment = new()
    {
        Name = nameof(ViewPayment)
    };

    public static readonly OperationAuthorizationRequirement UploadConfirmation = new()
    {
        Name = nameof(UploadConfirmation)
    };

    // In OrderOperations.cs:
    public static readonly OperationAuthorizationRequirement FileComplaint = new()
    {
        Name = nameof(FileComplaint)
    };
}