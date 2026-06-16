# AGENTS.md

## Cursor Cloud specific instructions

### What this repo is
This repository is a single-file C# console utility (`Program.cs`). There is **no `.csproj`, no `.sln`, no `global.json`, no tests, no lint config, and no database**. It is run as a **.NET file-based app** (a .NET 10+ feature that runs a loose `.cs` file directly).

What the program does: it prompts (in Arabic), waits for a key press, then loops `i = 8818..8918` and opens `https://codl.99.com/sp_zf/Conquista_v{i}.exe` in the default browser via `Process.Start(UseShellExecute = true)` (→ `xdg-open` → Google Chrome), sleeping 1.5s between each.

### Toolchain
- .NET 10 SDK is installed system-wide at `/usr/share/dotnet` with `dotnet` on `PATH` (symlinked into `/usr/local/bin`). Verify with `dotnet --info`.
- There are no NuGet/package dependencies to restore for the current single-file repo.

### Build / run
- Build: `dotnet build Program.cs`
- Run: `dotnet run Program.cs`
- There are no lint or automated test commands (no project/test config exists).

### Non-obvious gotchas
- The app calls `Console.ReadKey()`, so it **requires a real TTY**. It will throw if stdin is redirected/piped. Run it inside an interactive terminal or a `tmux` PTY (then send a key, e.g. `tmux send-keys ... Space`).
- To actually open the browser you need a display: run with `DISPLAY=:1` (the cloud desktop). Without a display the `Process.Start` call will fail.
- The loop opens **101 URLs** (8818–8918) ~1.5s apart, flooding the browser with tabs. If you only need to verify it works, press `Ctrl+C` after the first URL(s) open. (Stopping a desktop run can be briefly blocked by a Chrome/keyring dialog the first time the browser launches.)
