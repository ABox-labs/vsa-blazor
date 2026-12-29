# Views

This document says how an app shows its presenters in Blazor, and how it calls the browser. Read it before you add views to an app. The [app guide](https://github.com/ABox-labs/vsa/blob/main/docs/app.md) of VSA says how to make the app and its presenters.

`ABox.Vsa.Blazor` shows presenters in Blazor components that run on the server. The app stays a library, and AppHost generates the web project.

## Add views to an app

1. Change the SDK of the project to `Microsoft.NET.Sdk.Razor`, and add the package:

   ```xml
   <Project Sdk="Microsoft.NET.Sdk.Razor">
     <Sdk Name="ABox.AppHost.Wrapper" Version="<version>" />
     <PropertyGroup>
       <TargetFramework>net10.0</TargetFramework>
     </PropertyGroup>
     <ItemGroup>
       <PackageReference Include="ABox.Vsa.Blazor" Version="<version>" />
     </ItemGroup>
   </Project>
   ```

2. Add the host `Web` to `apphost.json`. If the app has more hosts, set `APPHOST_HOST=Web` to start this one.
3. Put the components in `App/Views/`. The page root inherits `ViewsRoot`, and an app has one:

   ```razor
   @inherits ViewsRoot
   <!DOCTYPE html>
   <html>
   <head><base href="/" /></head>
   <body>
       <Routes @rendermode="InteractiveServer" />
       <script src="_framework/blazor.web.js"></script>
   </body>
   </html>
   ```

   `Routes` is the component with the `Router` of Blazor. `_Imports.razor` needs these lines:

   ```razor
   @using Microsoft.AspNetCore.Components.Routing
   @using Microsoft.AspNetCore.Components.Web
   @using static Microsoft.AspNetCore.Components.Web.RenderMode
   @using ABox.Vsa.Blazor.Views
   ```

4. A page injects the presenter and gives it to its components. A component of one presenter inherits `PresenterComponent<T>`:

   ```razor
   @inherits PresenterComponent<NotebookPresenter>
   <button disabled="@Presenter.Create.Busy" @onclick="@(() => Presenter.CreateAsync("hello"))">Add</button>
   ```

   A component of more presenters inherits `PresenterWatcher` and calls `Watch(first, second)`.

5. To publish, use the generated project: `dotnet publish obj/host/<App>.Host.csproj -o out`. The output also contains the `.json` files of the project folder, so keep the data of the app in another folder.

If you write the web project yourself, use `Microsoft.NET.Sdk.Web`, and set `RequiresAspNetWebAssets` to `true`.

## Call the browser

To call the browser, send a request through `IBus`: `AskConfirm`, `CopyText`, `OpenTab`, `ReadLocal` or `WriteLocal`. For another function, derive a record from `JsRequest<T>`. Outside a view, the result is an error.
