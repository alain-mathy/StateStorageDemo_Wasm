🚀 Wasm Demo — Overview

This demo shows how the package StateStorage behaves when a page is rendered entirely in WebAssembly inside a Blazor Auto application.

Even though the global configuration uses:

    builder.Services.AddStateStorage(options => options.UseAuto());

Auto mode detects that the page is rendered client-side, and therefore selects the Wasm backend automatically.

In Wasm backend:

    Storage = localStorage

    Requires JavaScript

    Uses the JS module:
    _content/StateStorage/stateStorage.mjs

    Persists across page reloads

    Isolated per browser

📂 Page included

🔹 /profile-client 

— Auto (Client-rendered)

This page is rendered in WebAssembly and therefore uses:
| Property | Value |
| --- | --- |
| Rendering | Client-side (WASM) |
| Backend | **Wasm** |
| Storage | **localStorage** |
| JS required | Yes |
| Persistence | Browser localStorage |

Each browser instance has its own isolated storage.

⚙️ How Wasm Backend Works

When rendered in WebAssembly, StateStorage uses WasmStateStorage, which:

    stores values in window.localStorage

    persists across page reloads

    is scoped to the browser and domain

    requires the JS module to be loaded

The JS module is automatically served from:

    /_content/StateStorage/stateStorage.mjs

This module is included in the NuGet package.

🧪 How to Test

✔ 1. Navigate to:
Code

    /profile-client

✔ 2. Perform the operations

    Save → stores the value in localStorage

    Load → retrieves the value

    Exists → checks if the key exists

    Remove → deletes the key

✔ 3. Expected behavior

The value persists after page refresh

The value persists after navigation

The value disappears only if:

    you clear localStorage
    you use a different browser
    you use private mode

✔ 4. Browser storage check

Open DevTools → Application → Storage → Local Storage

You should see:

    StateStorage_<key>

This confirms the Wasm backend is active.

🧩 What This Demo Proves

    Auto mode correctly detects client-side rendering

    Wasm backend uses localStorage

    The JS module is correctly served from the RCL

    The API is identical to Server and Auto modes

    Data persists across refreshes

    No server interaction is required


📌 Notes

    Wasm backend requires JavaScript to be enabled.

    Storage is per browser and per domain.

    Data persists until manually removed.

    This backend is automatically selected by Auto mode when rendering in WebAssembly.