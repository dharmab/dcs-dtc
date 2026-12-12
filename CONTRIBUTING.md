# Contributing

DTC has two parts:

- A Windows Forms application in C#, in `dcs-dtc/`.
- Lua scripts that run inside DCS, in `dcs-dtc/DCS/`. The installer copies them to `Saved Games\DCS`.

## Tools

| Tool                                                                         | Purpose                         |
| ---------------------------------------------------------------------------- | ------------------------------- |
| [.NET SDK](https://dotnet.microsoft.com/download) 10 or later                | Build, lint, and test C#        |
| [CSharpier](https://csharpier.com/)                                          | Format C#                       |
| [StyLua](https://github.com/JohnnyMorganz/StyLua)                            | Format Lua                      |
| [lua-language-server](https://luals.github.io/)                              | Lint and type check Lua         |
| [LuaJIT](https://luajit.org/) or Lua 5.1                                     | Run the Lua tests               |

`dotnet tool restore` installs CSharpier at the version in `dotnet-tools.json`. On macOS, Homebrew installs the others: `brew install dotnet stylua lua-language-server luajit`.

## Checks

The `Makefile` contains the commands that CI runs. Run `make help` to list the targets. If you don't have `make`, such as on Windows, run the commands from the `Makefile` directly.

Before you push, run:

```sh
make format
make check
```

If you commit a change that only reformats code, such as after a formatter upgrade, add the commit to `.git-blame-ignore-revs` after it merges. Otherwise, `git blame` attributes every reformatted line to that commit.

`make check` runs the formatters in check mode, builds the solution, lints the Lua scripts, and runs the Lua tests. The C# tests need the Windows Desktop runtime, so `make check` leaves them out. Run `make test-cs` on Windows. CI runs the C# tests in the Build workflow on a Windows runner.

### C#

`Directory.Build.props` treats compiler and analyzer warnings as errors. The analyzer rules and their severities are set in `.editorconfig`. See [Code analysis in .NET](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/overview).

CSharpier does not format `*.Designer.cs` files, because the Visual Studio Windows Forms designer rewrites them.

The tests are in `tests/DTC.Tests` and use [xUnit](https://xunit.net/).

### Lua

DCS runs the scripts on Lua 5.1. lua-language-server checks them against Lua 5.1 and the stubs in `lua-types/`. The stubs declare the DCS functions and modules that the scripts use, such as `GetDevice`, `list_indication`, and `dxgui`. DCS does not document most of these APIs. If a script uses a DCS function that is not in the stubs, add it to the stubs. Otherwise, lua-language-server reports it as undefined.

The stubs use [LuaLS annotations](https://luals.github.io/wiki/annotations/). Editors with a lua-language-server extension read `.luarc.json` and offer completion and type checking for the scripts.

The tests are in `tests/lua`. `tests/lua/harness.lua` loads scripts into an environment with mock DCS globals. Run a test file directly with:

```sh
luajit tests/lua/run.lua tests/lua/commonFunctions_test.lua
```
