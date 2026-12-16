---Loads DTC's DCS scripts into an environment with mock DCS globals, and
---provides a minimal test runner.
local Harness = {}

local testsDir = debug.getinfo(1, "S").source:match("^@(.*)/[^/]*$") or "."
Harness.scriptsDir = testsDir .. "/../../dcs-dtc/DCS"

-- lfs.writedir() returns this prefix. The scripts load each other with
-- dofile(lfs.writedir() .. "Scripts/DCSDTC/..."), and the mock dofile maps the
-- prefix to dcs-dtc/DCS.
local WRITEDIR = "SavedGames/DCS/"

---A file that records what the scripts write to it.
---@class MockFile: file*
---@field written string[] Each string that the scripts wrote, in order

---Return a mock file that records what the scripts write to it.
---@return MockFile
local function newFile()
    ---@type MockFile
    local file = { written = {} }
    function file:write(...)
        for _, s in ipairs({ ... }) do
            self.written[#self.written + 1] = s
        end
    end
    function file:flush() end
    function file:close() end
    return file
end

---A cockpit control that the scripts set, with performClickableAction or LoSetCommand.
---@class MockAction
---@field device integer|"LoSetCommand" Device ID, or "LoSetCommand"
---@field argument integer Command ID
---@field value number?

---@class MockDevice: Device

---@class MockUDPSocket: UDPSocket

---@class MockTCPServer: TCPServer

---@class MockTCPClient: TCPClient

---Mock DCS state that records what the scripts send to DCS. Harness.load returns it.
---@class Mocks
---@field logged { level: integer, message: string }[] Each log.write call, in order
---@field indications table<integer, string> The text that list_indication returns for each indicator ID
---@field selfData { Name: string }? The value that LoGetSelfData returns. The scripts read only Name.
---@field actions MockAction[] Each performClickableAction and LoSetCommand call, in order
---@field arguments table<integer, table<integer, number>> arguments[device][argument] is the value that get_argument_value returns
---@field sent { data: string, port: integer }[] Each UDP datagram that the scripts send, in order
---@field received string[] Scripts that the next TCP clients send, in order
---@field time number The clock that socket.gettime returns
---@field tick number Seconds that each socket.gettime call advances the clock, so that DTC_Wait ends without real time passing
---@field files table<string, MockFile> Each file that the scripts opened, by path
---@field camera { p: LoPosition } The value that LoGetCameraPosition returns
---@field log table
---@field list_indication fun(id: integer): string
---@field LoGetSelfData fun(): { Name: string }?
---@field GetDevice fun(id: integer): MockDevice
---@field LoSetCommand fun(command: integer, value?: number)
---@field LoGetCameraPosition fun(): { p: LoPosition }
---@field LoGetAltitude fun(x: number, z: number): number
---@field LoLoCoordinatesToGeoCoordinates fun(x: number, z: number): { latitude: number, longitude: number }
---@field lfs table
---@field socket table
---@field io table

---Return mock globals that record what the scripts send to DCS.
---@return Mocks
local function newMocks()
    -- The function fields are set below, because they read `mocks`.
    ---@type Mocks
    ---@diagnostic disable-next-line: missing-fields
    local mocks = {
        logged = {},
        indications = {},
        selfData = nil,
        actions = {},
        arguments = {},
        sent = {},
        received = {},
        time = 0,
        tick = 0.05,
        files = {},
        camera = { p = { x = 100, y = 0, z = 200 } },
    }
    mocks.log = {
        INFO = 8,
        ERROR = 2,
        write = function(_, level, message)
            mocks.logged[#mocks.logged + 1] = { level = level, message = message }
        end,
    }
    mocks.list_indication = function(id)
        return mocks.indications[id] or ""
    end
    mocks.LoGetSelfData = function()
        return mocks.selfData
    end
    mocks.GetDevice = function(id)
        ---@type MockDevice
        local device = {}
        function device:performClickableAction(argument, value)
            mocks.actions[#mocks.actions + 1] = { device = id, argument = argument, value = value }
        end
        ---@diagnostic disable-next-line: name-style-check
        function device:get_argument_value(argument)
            local values = mocks.arguments[id] or {}
            return values[argument] or 0
        end
        return device
    end
    mocks.LoSetCommand = function(command, value)
        mocks.actions[#mocks.actions + 1] = { device = "LoSetCommand", argument = command, value = value }
    end
    mocks.LoGetCameraPosition = function()
        return mocks.camera
    end
    mocks.LoGetAltitude = function(x, z)
        return x + z
    end
    mocks.LoLoCoordinatesToGeoCoordinates = function(x, z)
        return { latitude = x / 10, longitude = z / 10 }
    end
    mocks.lfs = {
        writedir = function()
            return WRITEDIR
        end,
        currentdir = function()
            return "DCS"
        end,
    }
    mocks.socket = {
        gettime = function()
            mocks.time = mocks.time + mocks.tick
            return mocks.time
        end,
        try = function(...)
            return ...
        end,
        udp = function()
            ---@type MockUDPSocket
            local udp = {}
            function udp:settimeout() end
            function udp:sendto(data, _, port)
                mocks.sent[#mocks.sent + 1] = { data = data, port = port }
                return #data
            end
            return udp
        end,
        bind = function()
            ---@type MockTCPServer
            local server = {}
            function server:settimeout() end
            function server:accept()
                local script = table.remove(mocks.received, 1)
                if script == nil then
                    return nil
                end
                ---@type MockTCPClient
                local client = {}
                function client:settimeout() end
                function client:receive()
                    return script
                end
                function client:close() end
                return client
            end
            return server
        end,
    }
    mocks.io = setmetatable({
        open = function(path)
            local file = newFile()
            mocks.files[path] = file
            return file
        end,
    }, { __index = io })
    return mocks
end

---Load scripts into a new environment. The environment reads standard
---library globals from _G. Each test gets its own environment, so globals
---that one test's scripts define do not leak into another test.
---@param ... string Script paths relative to dcs-dtc/DCS
---@return table env The scripts' globals
---@return Mocks mocks
function Harness.load(...)
    local mocks = newMocks()
    local env = setmetatable({
        log = mocks.log,
        list_indication = mocks.list_indication,
        LoGetSelfData = mocks.LoGetSelfData,
        GetDevice = mocks.GetDevice,
        LoSetCommand = mocks.LoSetCommand,
        LoGetCameraPosition = mocks.LoGetCameraPosition,
        LoGetAltitude = mocks.LoGetAltitude,
        LoLoCoordinatesToGeoCoordinates = mocks.LoLoCoordinatesToGeoCoordinates,
        lfs = mocks.lfs,
        io = mocks.io,
        package = { path = "", cpath = "" },
    }, { __index = _G })
    env._G = env

    local function run(path)
        local chunk = assert(loadfile(Harness.scriptsDir .. "/" .. path))
        setfenv(chunk, env)
        return chunk()
    end

    env.dofile = function(path)
        local relative = path:gsub("\\", "/"):match("^" .. WRITEDIR .. "Scripts/(.*)$")
        assert(relative, "unexpected dofile path " .. path)
        return run(relative)
    end
    env.require = function(name)
        assert(name == "socket", "unexpected require " .. name)
        return mocks.socket
    end
    -- DCS runs every script in one global table, so a chunk that DCSDTC.lua loads from an
    -- upload sees the DCS functions. Lua 5.1 gives new chunks the real globals instead.
    env.loadstring = function(source, name)
        local chunk, err = loadstring(source, name)
        if chunk then
            setfenv(chunk, env)
        end
        return chunk, err
    end
    -- The scripts write their log with DTC_Log, which needs the log file that DCSDTC.lua opens.
    env.DTC_logFile = newFile()

    for _, path in ipairs({ ... }) do
        run(path)
    end
    return env, mocks
end

---Return the messages that the scripts wrote with DTC_Log.
---@param env table
---@return string
function Harness.logText(env)
    return table.concat(env.DTC_logFile.written)
end

local tests = {}
local currentFile

---Register a test. `Harness.run` runs it after loading all test files.
---@param name string
---@param fn fun() Fails the test by raising an error
function Harness.test(name, fn)
    tests[#tests + 1] = { name = name, fn = fn, file = currentFile }
end

---@param value any
---@return string
local function describe(value)
    if type(value) == "string" then
        return string.format("%q", value)
    end
    return tostring(value)
end

---Raise an error unless `actual == expected`.
---@param actual any
---@param expected any
---@param message? string
function Harness.eq(actual, expected, message)
    if actual ~= expected then
        error(
            (message and (message .. ": ") or "") .. "expected " .. describe(expected) .. ", got " .. describe(actual),
            2
        )
    end
end

---Load test files, run every registered test, and exit non-zero on failure.
---@param files string[] Test file paths
function Harness.run(files)
    for _, file in ipairs(files) do
        currentFile = file:match("([^/]+)$")
        dofile(file)
    end

    local failed = 0
    for _, t in ipairs(tests) do
        local ok, err = xpcall(t.fn, debug.traceback)
        if ok then
            io.write("ok    ", t.file, ": ", t.name, "\n")
        else
            failed = failed + 1
            io.write("FAIL  ", t.file, ": ", t.name, "\n", err, "\n")
        end
    end

    io.write(string.format("\n%d passed, %d failed\n", #tests - failed, failed))
    os.exit(failed == 0 and 0 or 1)
end

return Harness
