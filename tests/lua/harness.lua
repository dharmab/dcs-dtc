---Loads DTC's DCS scripts into an environment with mock DCS globals, and
---provides a minimal test runner.
local Harness = {}

local testsDir = debug.getinfo(1, "S").source:match("^@(.*)/[^/]*$") or "."
Harness.scriptsDir = testsDir .. "/../../dcs-dtc/DCS"

---Return mock globals that record what the scripts send to DCS.
---@return table
local function newMocks()
    local mocks = {
        logged = {},
        indications = {},
        selfData = nil,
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
    return mocks
end

---Load scripts into a new environment. The environment reads standard
---library globals from _G. Each test gets its own environment, so globals
---that one test's scripts define do not leak into another test.
---@param ... string Script paths relative to dcs-dtc/DCS
---@return table env The scripts' globals
---@return table mocks Mock DCS state. Set `indications[id]` to the text that `list_indication(id)` returns, and `selfData` to the table that `LoGetSelfData()` returns.
function Harness.load(...)
    local mocks = newMocks()
    local env = setmetatable({
        log = mocks.log,
        list_indication = mocks.list_indication,
        LoGetSelfData = mocks.LoGetSelfData,
    }, { __index = _G })
    env._G = env
    for _, path in ipairs({ ... }) do
        local chunk = assert(loadfile(Harness.scriptsDir .. "/" .. path))
        setfenv(chunk, env)
        chunk()
    end
    return env, mocks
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
