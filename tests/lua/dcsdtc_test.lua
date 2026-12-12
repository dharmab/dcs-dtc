local h = require("harness")

---Return a string that describes each recorded action, one per line.
---@param actions table[]
---@return string
local function describe(actions)
    local lines = {}
    for _, a in ipairs(actions) do
        lines[#lines + 1] = tostring(a.device) .. " " .. tostring(a.argument) .. " " .. tostring(a.value)
    end
    return table.concat(lines, "\n")
end

---Call LuaExportBeforeNextFrame until the upload finishes.
---@param env table
---@param mocks table
local function runFrames(env, mocks)
    for _ = 1, 1000 do
        env.LuaExportBeforeNextFrame()
        local last = mocks.sent[#mocks.sent]
        if last and last.data == "hideuploadinprogress" then
            return
        end
    end
    error("upload did not finish")
end

h.test("DTC_ExecCommand presses and releases a cockpit button", function()
    local env, mocks = h.load("DCSDTC.lua")

    env.DTC_ExecCommand(17, 3001, 220, 1, 0)

    h.eq(describe(mocks.actions), "17 3001 1\n17 3001 0")
end)

h.test("DTC_ExecCommand with a delay of -1 does not release the button", function()
    local env, mocks = h.load("DCSDTC.lua")

    env.DTC_ExecCommand(17, 3001, -1, 0.3, 0)

    h.eq(describe(mocks.actions), "17 3001 0.3")
end)

h.test("DTC_ExecCommand sends LoSetCommand for devices -2 and -1", function()
    local env, mocks = h.load("DCSDTC.lua")

    env.DTC_ExecCommand(-2, 1285, 150, 1, 0)
    env.DTC_ExecCommand(-2, 1286, -1, 1, 0)
    env.DTC_ExecCommand(-1, 1287, 150, 1, 0)

    h.eq(
        describe(mocks.actions),
        "LoSetCommand 1285 1\nLoSetCommand 1285 0\nLoSetCommand 1286 1\nLoSetCommand 1287 nil"
    )
end)

h.test("DTC_Wait waits until the clock passes the delay", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.time = 10

    env.DTC_Wait(1000)

    h.eq(mocks.time > 11, true)
end)

h.test("an uploaded script runs as a coroutine across frames", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.received[1] = "DTC_ExecCommand(17, 3001, 0, 1, 0)\nDTC_Wait()\nDTC_ExecCommand(17, 3002, -1, 1, 100)"

    runFrames(env, mocks)

    h.eq(describe(mocks.actions), "17 3001 1\n17 3001 0\n17 3002 1")
    h.eq(mocks.sent[1].data, "showuploadinprogress")
    h.eq(mocks.sent[1].port, 43001)
    h.eq(mocks.sent[#mocks.sent].data, "hideuploadinprogress")
end)

h.test("a script with a syntax error is logged and not run", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.received[1] = "DTC_ExecCommand(17, "

    env.LuaExportBeforeNextFrame()

    h.eq(#mocks.sent, 0)
    h.eq(h.logText(env):find("Error loading function", 1, true) ~= nil, true)
end)

h.test("a script that fails while running hides the upload message", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.received[1] = "DTC_ExecCommand(17, 3001, 0, 1, 0)\nerror('boom')"

    runFrames(env, mocks)

    h.eq(#mocks.actions, 2)
    h.eq(h.logText(env):find("Error in coroutine", 1, true) ~= nil, true)
end)

h.test("LuaExportAfterNextFrame sends the aircraft, position, and commands", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.selfData = { Name = "F-16C_50" }
    mocks.arguments[0] = { [187] = 1 }

    env.LuaExportAfterNextFrame()

    h.eq(
        mocks.sent[1].data,
        '{"model": "F16C", "latitude": "10", "longitude": "20", "elevation": "300", "upload": "1", '
            .. '"pilot": "0", "cpg": "0", "showDTC": "0", "hideDTC": "0", "toggleDTC": "0"}'
    )
    h.eq(mocks.sent[1].port, 43000)
end)

h.test("LuaExportAfterNextFrame calls each aircraft's frame function", function()
    local cases = {
        "F-16C_50",
        "FA-18C_hornet",
        "F-15ESE",
        "AH-64D_BLK_II",
        "C-130J-30",
        "A-10C_2",
        "CH-47Fbl1",
        "AV8BNA",
        "F-14BU",
        "OH-58D",
        "Ka-50_3",
        "Su-27",
    }
    for _, name in ipairs(cases) do
        local env, mocks = h.load("DCSDTC.lua")
        mocks.selfData = { Name = name }

        env.LuaExportAfterNextFrame()

        h.eq(#mocks.sent, 1, name)
    end
end)

h.test("LuaExportStart calls the export script that DTC replaced", function()
    local env = h.load("DCSDTC.lua")
    local called = false
    -- DCSDTC.lua saves LuaExportStart when it loads, so reload it with an upstream function.
    env.LuaExportStart = function()
        called = true
    end
    env.dofile("SavedGames/DCS/Scripts/DCSDTC.lua")

    env.LuaExportStart()

    h.eq(called, true)
end)
