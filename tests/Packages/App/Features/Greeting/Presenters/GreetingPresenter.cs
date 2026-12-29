using ABox.Messages.Bus;
using ABox.Vsa.Presenters;

namespace Packages.App.Features.Greeting.Presenters;

public sealed class GreetingPresenter(IBus bus): Presenter(bus)
{
    public string Text => "Hello from a presenter";
}
