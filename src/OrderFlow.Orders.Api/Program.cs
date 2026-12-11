using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application;
using OrderFlow.Application.Orders;
using OrderFlow.Infrastructure;
using OrderFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var (status, title) = exception is ArgumentException
            ? (StatusCodes.Status400BadRequest, exception.Message)
            : (StatusCodes.Status500InternalServerError, "An unexpected error occurred.");

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = title });
    });
});

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/orders", async (CreateOrderCommand command, IMediator mediator, CancellationToken ct) =>
{
    var id = await mediator.Send(command, ct);
    return Results.Created($"/orders/{id}", new { id });
});

app.MapGet("/orders/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
{
    var order = await mediator.Send(new GetOrderByIdQuery(id), ct);
    return order is null ? Results.NotFound() : Results.Ok(order);
});

app.MapGet("/health", () => Results.Ok("healthy"));

// Aplica migrations ao subir (ok para portfólio/dev)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    db.Database.Migrate();
}

app.Run();