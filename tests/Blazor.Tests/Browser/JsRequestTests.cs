using ABox.Composition;
using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;
using ABox.Vsa.Blazor.Browser;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Blazor.Tests.Browser;

public sealed class JsRequestTests
{
    [Test]
    public async Task A_request_outside_a_view_gives_an_error()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        new CompositionRoot().Detect(typeof(JsRequestTests).Assembly).InstallTo(builder.Services);
        await using WebApplication app = builder.Build();
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();

        Result<bool> confirmed = await scope.ServiceProvider.GetRequiredService<IBus>().Send(new AskConfirm("Delete the note?"));

        Assert.That(confirmed.Error?.Message, Does.Contain(nameof(AskConfirm)));
    }
}
