# lua-types

This directory contains [lua-language-server](https://luals.github.io/) type stubs for the DCS functions and modules that DTC's scripts use, such as `GetDevice`, `list_indication`, `dxgui`, and LuaSocket. Each stub declares a function's parameter and return types with [LuaLS annotations](https://luals.github.io/wiki/annotations/). The stubs declare only what DTC uses. DCS does not document most of these APIs. The comment at the top of each file links to the documentation that exists.

| File | Declares |
| --- | --- |
| `export.lua` | The Export environment, where `DCSDTC.lua` runs: `GetDevice`, `list_indication`, and the `Lo*` functions |
| `gui.lua` | The GameGUI hooks environment, where `Hooks/DCSDTCHook.lua` and `DCSDTC/hook.lua` run: `log`, `DCS`, and `Export` |
| `dxgui.lua`, `DialogLoader.lua`, `ListBoxItem.lua` | DCS's GUI library, which the dialogs use |
| `Input.lua` | DCS's input bindings, which the kneeboard uses to lock the keyboard |
| `lfs.lua` | LuaFileSystem, with DCS's `lfs.writedir` |
| `socket.lua` | LuaSocket |
| `terrain.lua` | DCS's terrain module, which converts map coordinates |

Without the stubs, lua-language-server reports every DCS global as undefined. With them, `lua-language-server --check` reports a misspelled function or an argument of the wrong type. DCS reports these errors only when it runs the faulty line, which can be partway through an upload.

## Usage

`.luarc.json` at the repository root adds this directory to `workspace.library`. Editors with a lua-language-server extension read that file. To check the scripts from the command line, run:

```sh
make lint-lua
```

If a script calls a DCS function that is not in the stubs, add the function to the file for its environment. Otherwise, lua-language-server reports it as undefined.

DCS names some functions and globals in snake case or lowercase, such as `list_indication` and `lfs`. The files that declare these names disable the `name-style-check` diagnostic, so that the naming rules in `.luarc.json` apply only to DTC's code.
