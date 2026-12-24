# Contributing

DTC has two parts:

- A Windows Forms application in C#, in `dcs-dtc/`.
- Lua scripts that run inside DCS, in `dcs-dtc/DCS/`. The installer copies them to `Saved Games\DCS`.

## Tools

| Tool                                                          | Purpose                          |
| ------------------------------------------------------------- | -------------------------------- |
| [.NET SDK](https://dotnet.microsoft.com/download) 11 or later | Build, lint, and test C#         |
| [CSharpier](https://csharpier.com/)                           | Format C#                        |
| [StyLua](https://github.com/JohnnyMorganz/StyLua)             | Format Lua                       |
| [lua-language-server](https://luals.github.io/)               | Lint and type check Lua          |
| [LuaJIT](https://luajit.org/) or Lua 5.1                      | Run the Lua tests                |
| [jq](https://jqlang.org/)                                     | Run the C# tests outside Windows |

`dotnet tool restore` installs CSharpier at the version in `dotnet-tools.json`. On macOS, Homebrew installs the others: `brew install dotnet stylua lua-language-server luajit`. macOS 15 and later include jq.

## Debug Builds

To test a change in DCS without the installer, build a Debug DTC:

```sh
make build-debug
```

The build is in `artifacts/debug`. Copy the folder to a Windows computer with DCS and run `DTC.exe`. The folder includes the .NET runtime. When it starts, DTC copies the Lua scripts from the folder to `Saved Games\DCS\Scripts`, as the installed DTC does, and asks you to restart DCS if a script changed. The Debug build replaces the installed DTC's scripts, and uses the same settings and presets in `Documents\DCS-DTC`.

`make build-debug` also runs on macOS and Linux. On Windows, `dotnet run --project dcs-dtc/DTC.csproj` builds and starts DTC in one step.

The Build workflow uploads the same build as the `dtc-debug` artifact on every run, including pull requests. To test a pull request without building, download the artifact from the workflow run's summary page.

## Releases

The Build workflow in `.github/workflows/build.yaml` builds the installer, `dtc-setup.msi`, on pushes to `main` and on pull requests. When you push a version tag, the workflow also creates a [GitHub release](https://docs.github.com/repositories/releasing-projects-on-github/about-releases) for the tag and uploads the installer as `dtc-setup-<tag>.msi`.

Version tags have the format `<major>.<minor>.<patch>`, e.g. `11.2.0`, with an optional `-alpha.<n>` or `-beta.<n>` label, e.g. `11.2.0-beta.1`. A tag with a label creates a prerelease. To release, tag the commit on `main` and push the tag:

```sh
git tag 11.2.0-beta.1
git push origin 11.2.0-beta.1
```

`installer/Set-Version.ps1` writes the tag into `dcs-dtc/DTC.csproj` and `installer/installer.vdproj` before the build. You don't need to change the version in either file before you tag. DTC shows the full version, such as `11.2.0-beta.1`. Windows Installer versions have no label, so Settings → Apps → Installed apps shows `11.2.0`. `installer/Set-SameVersionUpgrades.ps1` changes the built installer so that `11.2.0` replaces an installed `11.2.0-beta.1`. Without it, Windows would list both.

The workflow creates the release with empty notes. To add notes, edit the release on GitHub after the workflow finishes.

## Checks

The `Makefile` contains the commands that CI runs. Run `make help` to list the targets. If you don't have `make`, such as on Windows, run the commands from the `Makefile` directly.

Before you push, run:

```sh
make format
make check
```

If you commit a change that only reformats code, such as after a formatter upgrade, add the commit to `.git-blame-ignore-revs` after it merges. Otherwise, `git blame` attributes every reformatted line to that commit.

`make check` runs the formatters in check mode, builds the solution, lints the Lua scripts, and runs the C# and Lua tests.

The C# test project targets Windows, so its `runtimeconfig.json` requires the Windows Desktop runtime. On macOS and Linux, `make test-cs` builds the tests without the Windows runtime identifier and removes the Windows Desktop runtime from `runtimeconfig.json` with jq. Without the Windows Desktop runtime, a test that loads Windows Forms fails. Mark such a test with `[Trait("Requires", "WindowsForms")]`, and `make test-cs` skips it outside Windows.

### C#

`Directory.Build.props` treats compiler and analyzer warnings as errors. The analyzer rules and their severities are set in `.editorconfig`. See [Code analysis in .NET](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/overview).

CSharpier does not format `*.Designer.cs` files, because the Visual Studio Windows Forms designer rewrites them.

The tests are in `tests/DTC.Tests` and use [xUnit](https://xunit.net/). They record the current behavior of the app, so that a refactor or upgrade that changes behavior fails a test.

`tests/DTC.Tests/Fixtures/Presets` contains preset files in the format that DTC saves to disk, including presets from DTC 7 and earlier (`V1-*.json`). The tests load each fixture, save it again, and run the aircraft's uploader on it. Don't regenerate the fixtures from the current code. Users' saved presets don't change when the code does, so the fixtures must not change either.

Many tests compare output to a snapshot file in a `Snapshots` folder next to the test. For example, `Uploaders/Snapshots/F16C.lua` contains the Lua script that the F-16C uploader sends to DCS for `Fixtures/Presets/F16C.json`. If you change behavior on purpose, update the snapshots and review their diff before you commit:

```sh
UPDATE_SNAPSHOTS=1 make test-cs
git diff tests/DTC.Tests
```

`xunit.runner.json` runs the tests under the invariant culture. Parts of the app format numbers with the current culture, so without it the snapshots would depend on the machine's locale.

### Lua

DCS runs the scripts on Lua 5.1. lua-language-server checks them against Lua 5.1 and the stubs in `lua-types/`. The stubs declare the DCS functions and modules that the scripts use, such as `GetDevice`, `list_indication`, and `dxgui`. See [`lua-types/README.md`](lua-types/README.md).

The scripts and stubs declare types with [LuaLS annotations](https://luals.github.io/wiki/annotations/). Annotate each function with `---@param` and `---@return`, and declare a `---@class` for a table that a function receives, such as the `data` tables of the F-16 `ExecCmd` functions. Editors with a lua-language-server extension read `.luarc.json` and offer completion and type checking for the scripts. `make lint-lua` fails on any diagnostic in the scripts and tests, including hints such as an unused local. To ignore a value, name it `_`.

`.luarc.json` sets naming rules with `nameStyle.config`, which uses the [EmmyLuaCodeStyle name style options](https://github.com/CppCXY/EmmyLuaCodeStyle/blob/master/docs/name_style_EN.md):

| Name | Style |
| --- | --- |
| Global functions and variables | `DTC_` prefix, such as `DTC_F16C_ExecCmd_SelectHARM`, or PascalCase |
| Local functions | camelCase |
| Locals | camelCase, or UPPER_SNAKE_CASE for constants |
| Parameters | camelCase |
| Classes | PascalCase |

The C# uploaders call `DTC_<aircraft>_ExecCmd_*` and `DTC_<aircraft>_CheckCondition_*` by name, so renaming one of these functions breaks the upload.

Each aircraft's `dcs-dtc/New/Uploader/Aircrafts/*/*Uploader.json` lists the DCS device and command IDs of its cockpit controls. A source generator in `DTCCodeGenerator` creates a C# class for each device.

`dcs-dtc/DCS/DCSDTC/devices.lua` contains the same IDs in the global table `DTC_Devices`, which `DCSDTC.lua` loads before the aircraft scripts. Use these IDs in the scripts instead of numbers, such as `DTC_ExecCommand(DTC_Devices.C130.CNI.Id, DTC_Devices.C130.CNI.LSK_L1, 150, 1, 100)`. lua-language-server reports a device or command that isn't in the file. To press a control that isn't in the JSON file, add it there, even if no C# uploader presses it.

`tests/DTC.Tests/Uploaders/DevicesLuaTests.cs` writes `devices.lua`. After you change a JSON file, run `UPDATE_SNAPSHOTS=1 make test-cs` to write it again. Otherwise, the C# tests fail.

`.luarc.json` doesn't enable lua-language-server's `codestyle-check` diagnostic. StyLua formats the scripts, and `codestyle-check` reports some of StyLua's output as errors, such as the indent of a continued line. With both enabled, `make format` would write code that `make lint-lua` rejects.

`make lint-lua` also checks the C# uploader snapshots against the annotations, with the configuration in `tests/lua/snapshots.luarc.json`. It reports a call with an argument of the wrong type, a missing argument, or a table without a required field. If you change what a C# uploader passes to a Lua function, update the function's annotations.

The tests are in `tests/lua`. `tests/lua/harness.lua` loads scripts into an environment with mock DCS and LuaSocket globals, and records the cockpit commands and network messages that the scripts send. The mock devices, sockets, and files are classes that inherit the stub classes, so lua-language-server checks them against the stubs. `uploader_contract_test.lua` checks that each C# uploader snapshot is valid Lua 5.1 and calls only `DTC_*` functions that the scripts define. Run a test file directly with:

```sh
luajit tests/lua/run.lua tests/lua/commonFunctions_test.lua
```
