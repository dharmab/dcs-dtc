local h = require("harness")

---Load hook.lua with the real upload dialog and stubs for the other dialogs.
---@return table hook
---@return table state The window's text and width, the clock, and the datagrams to receive
local function loadHook()
    local state = { text = nil, width = nil, time = 100, received = {} }
    local noop = function() end
    local window = setmetatable({
        coordLabel = {
            setText = function(_, text)
                state.text = text
            end,
        },
        setSize = function(_, width)
            state.width = width
        end,
    }, {
        __index = function()
            return noop
        end,
    })
    local otherDialog = setmetatable({ visible = false }, {
        __index = function()
            return noop
        end,
    })
    local modules = {
        terrain = {},
        dxgui = {
            GetScreenSize = function()
                return 1920, 1080
            end,
        },
        DialogLoader = {
            spawnDialogFromFile = function()
                return window
            end,
        },
        lfs = {
            writedir = function()
                return ""
            end,
        },
        socket = {
            gettime = function()
                return state.time
            end,
            udp = function()
                return {
                    setsockname = function()
                        return 1
                    end,
                    settimeout = noop,
                    receive = function()
                        return table.remove(state.received, 1), nil
                    end,
                }
            end,
        },
    }
    local env = setmetatable({ Export = { LoGetSelfData = noop } }, { __index = _G })
    env.require = function(name)
        return modules[name]
    end
    local function load(path)
        local chunk = assert(loadfile(h.scriptsDir .. "/" .. path:gsub("^Scripts/", "")))
        return setfenv(chunk, env)
    end
    env.loadfile = function(path)
        if path:find("uploadInProgress", 1, true) then
            return load(path)
        end
        return function()
            return otherDialog
        end
    end
    env.dofile = function(path)
        return env.loadfile(path)()
    end

    local hook = load("DCSDTC/hook.lua")()
    hook:onMissionLoadEnd()
    return hook, state
end

h.test("The hook shows a message from the DTC app and hides it after 8 seconds", function()
    local hook, state = loadHook()
    h.eq(state.width, 0)

    state.received = { "show_message:No preset open." }
    hook:onSimulationFrame()
    h.eq(state.text, "No preset open.")
    h.eq(state.width, 800)

    state.time = state.time + 7
    hook:onSimulationFrame()
    h.eq(state.width, 800)

    state.time = state.time + 1
    hook:onSimulationFrame()
    h.eq(state.width, 0)
end)

h.test("An upload replaces a message, and a message doesn't replace an upload", function()
    local hook, state = loadHook()

    state.received = { "show_message:First", "showuploadinprogress", "show_message:Second" }
    for _ = 1, 3 do
        hook:onSimulationFrame()
    end
    state.time = state.time + 60
    hook:onSimulationFrame()
    h.eq(state.text, "DTC UPLOAD IN PROGRESS")
    h.eq(state.width, 300)

    state.received = { "hideuploadinprogress" }
    hook:onSimulationFrame()
    h.eq(state.width, 0)
end)
