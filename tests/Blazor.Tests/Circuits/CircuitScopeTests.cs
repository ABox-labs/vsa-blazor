using ABox.Composition;
using ABox.Messages.Bus.Scopes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Blazor.Tests.Circuits;

public sealed class CircuitScopeTests
{
    [Test]
    public async Task An_open_circuit_gives_its_synchronization_context_to_the_message_scope()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        new CompositionRoot().Detect(typeof(CircuitScopeTests).Assembly).InstallTo(builder.Services);
        await using WebApplication app = builder.Build();
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        SynchronizationContext circuitContext = new();

        OpenCircuit(scope.ServiceProvider, circuitContext);

        Assert.That(scope.ServiceProvider.GetRequiredService<ScopeContext>().Context, Is.SameAs(circuitContext));
    }

    // A test cannot make a Circuit, and no handler of the package reads it.
    private static void OpenCircuit(IServiceProvider services, SynchronizationContext circuitContext)
    {
        SynchronizationContext? previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(circuitContext);
        try
        {
            foreach(CircuitHandler handler in services.GetServices<CircuitHandler>())
            {
                handler.OnCircuitOpenedAsync(null!, CancellationToken.None).GetAwaiter().GetResult();
            }
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }
}
