using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Authorization;

public sealed class LibrarianLoanHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Loan>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Loan resource)
    {
        if (context.User.IsInRole("Librarian") &&
            (requirement.Name == LoanOperations.Read.Name ||
             requirement.Name == LoanOperations.Cancel.Name ||
             requirement.Name == LoanOperations.Approve.Name ||
             requirement.Name == LoanOperations.Checkout.Name ||
             requirement.Name == LoanOperations.Return.Name))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}