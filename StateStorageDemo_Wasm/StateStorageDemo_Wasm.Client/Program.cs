using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using StateStorage.Abstractions;
using StateStorage.Core.Enums;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddStateStorage()
                .UseAuto()
                .UseFallback(StateStorageBackend.Wasm);

await builder.Build().RunAsync();
