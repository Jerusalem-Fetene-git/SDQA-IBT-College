using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Authorization;

public sealed class MemberOwnsLoanHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Loan>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Loan resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (context.User.IsInRole("Member") &&
            resource.MemberId.ToString() == userId &&
            (requirement.Name == LoanOperations.Read.Name ||
             requirement.Name == LoanOperations.Cancel.Name))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}