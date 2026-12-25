using MadWorldEU.Tenshu.DomainDrivenDevelopment;
using MadWorldEU.Tenshu.Emails;
using MadWorldEU.Tenshu.Mappings;
using Mediator;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MadWorldEU.Tenshu.Endpoints;

/// <summary>The HTTP endpoints for email registrations.</summary>
internal static class EmailRegistrationsEndpoints
{
    extension(WebApplication app)
    {
        /// <summary>Maps the email registration endpoints under <c>/email-registrations</c>.</summary>
        internal void AddEmailRegistrationsEndpoints()
        {
            var emailRegistrationsEndpoints = app.MapGroup("/email-registrations")
                .WithTags("Email Registrations");

            emailRegistrationsEndpoints.MapGet("", async Task<Results<Ok<GetEmailRegistrationsByOwnerResponse>, ProblemHttpResult>> (IMediator mediator, CancellationToken cancellationToken) =>
            {
                try
                {
                    var result = await mediator.Send(new GetEmailRegistrationsByOwnerQuery(GetCurrentUserId()), cancellationToken);
                    return TypedResults.Ok(result.ToResponse());
                }
                catch (DomainException exception)
                {
                    return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status400BadRequest);
                }
            })
            .ProducesProblem(StatusCodes.Status400BadRequest);

            emailRegistrationsEndpoints.MapPost("", async Task<Results<Created<AddEmailRegistrationResponse>, ProblemHttpResult>> (AddEmailRegistrationRequest request, IMediator mediator, CancellationToken cancellationToken) =>
            {
                try
                {
                    var result = await mediator.Send(request.ToCommand(GetCurrentUserId()), cancellationToken);
                    // There is no endpoint for a single registration yet, so the response has no Location header.
                    return TypedResults.Created((string?)null, result.ToResponse());
                }
                catch (DomainException exception)
                {
                    return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status400BadRequest);
                }
            })
            .ProducesProblem(StatusCodes.Status400BadRequest);

            // A hard delete: the registration is removed permanently. Another owner's registration is reported as not found.
            emailRegistrationsEndpoints.MapDelete("/{id:guid}", async Task<Results<NoContent, NotFound, ProblemHttpResult>> (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
            {
                try
                {
                    var result = await mediator.Send(new DeleteEmailRegistrationCommand(id, GetCurrentUserId()), cancellationToken);
                    return result.Deleted ? TypedResults.NoContent() : TypedResults.NotFound();
                }
                catch (DomainException exception)
                {
                    return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status400BadRequest);
                }
            })
            .ProducesProblem(StatusCodes.Status400BadRequest);
        }
    }

    // Placeholder until authentication is added: every request acts as this one user.
    // Replace it with the id of the logged-in user.
    private static Guid GetCurrentUserId() => Guid.Parse("478fe829-6186-4236-8d32-20ac5e153c58");
}
